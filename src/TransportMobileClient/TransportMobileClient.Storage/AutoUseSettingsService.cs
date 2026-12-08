using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
using NLog;
using TransportMobileClient.Utils;
using TransportMobileClient.ViewModels;

namespace TransportMobileClient.Storage;

public class AutoUsePriorityItem
{
	public int Id { get; set; }

	public bool IsEnabled { get; set; }
}

public class AutoUseSettingsService
{
	public const int AccountPaymentOptionId = -1;

	private const string StorageKey = "AutoUse.PriorityList";

	private static readonly ILogger Log = Logs.Get<AutoUseSettingsService>();

	private readonly SqliteRepository _rep;

	private readonly IApp _app;

	public AutoUseSettingsService(SqliteRepository rep, IApp app)
	{
		_rep = rep;
		_app = app;
	}

	public async Task<List<AutoUsePriorityItem>> GetAllItemsAsync()
	{
		List<AutoUsePriorityItem> saved = await LoadSavedRawAsync();
		List<Pass> passes = PassVersionFilter.Invoke(await _rep.Passes.All(), _app.VersionName).ToList();
		HashSet<int> validPassIds = new HashSet<int>(passes.Select((Pass p) => p.Id));

		List<AutoUsePriorityItem> result = new List<AutoUsePriorityItem>();
		HashSet<int> seenIds = new HashSet<int>();

		foreach (AutoUsePriorityItem item in saved)
		{
			if ((item.Id == AccountPaymentOptionId || validPassIds.Contains(item.Id)) && seenIds.Add(item.Id))
			{
				result.Add(new AutoUsePriorityItem
				{
					Id = item.Id,
					IsEnabled = item.IsEnabled
				});
			}
		}

		foreach (Pass pass in passes)
		{
			if (seenIds.Add(pass.Id))
			{
				result.Add(new AutoUsePriorityItem
				{
					Id = pass.Id,
					IsEnabled = false
				});
			}
		}

		if (seenIds.Add(AccountPaymentOptionId))
		{
			result.Add(new AutoUsePriorityItem
			{
				Id = AccountPaymentOptionId,
				IsEnabled = false
			});
		}

		return result;
	}

	public async Task SaveAllItemsAsync(List<AutoUsePriorityItem> items)
	{
		List<AutoUsePriorityItem> clean = new List<AutoUsePriorityItem>();
		HashSet<int> seen = new HashSet<int>();
		if (items != null)
		{
			foreach (AutoUsePriorityItem item in items)
			{
				if (seen.Add(item.Id))
				{
					clean.Add(new AutoUsePriorityItem
					{
						Id = item.Id,
						IsEnabled = item.IsEnabled
					});
				}
			}
		}
		string json = JsonConvert.SerializeObject(clean);
		await _rep.KeyValues.SetValue(StorageKey, json);
		Log.Debug($"Saved AutoUse.PriorityList ({clean.Count} items, enabled={clean.Count((AutoUsePriorityItem x) => x.IsEnabled)})");
	}

	private async Task<List<AutoUsePriorityItem>> LoadSavedRawAsync()
	{
		try
		{
			string json = await _rep.KeyValues.GetValue(StorageKey);
			if (string.IsNullOrWhiteSpace(json))
			{
				return new List<AutoUsePriorityItem>();
			}
			return JsonConvert.DeserializeObject<List<AutoUsePriorityItem>>(json) ?? new List<AutoUsePriorityItem>();
		}
		catch (Exception exception)
		{
			Log.Error(exception, "Failed to load AutoUse.PriorityList");
			return new List<AutoUsePriorityItem>();
		}
	}
}
