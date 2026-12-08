using System;
using System.Threading.Tasks;
using Newtonsoft.Json;
using NLog;
using TransportMobileClient.Utils;

namespace TransportMobileClient.Storage;

public enum AutoReplenishmentMode
{
	ByThreshold = 0,
	ToPassPriceMultiple = 1
}

public class AutoReplenishmentSettings
{
	public bool IsEnabled { get; set; }

	public AutoReplenishmentMode Mode { get; set; } = AutoReplenishmentMode.ByThreshold;

	public int ThresholdRubles { get; set; } = 100;

	public int AmountRubles { get; set; } = 200;

	public int PassPriceMultiplier { get; set; } = 1;
}

public class AutoReplenishmentSettingsService
{
	private const string StorageKey = "AutoReplenishment.SbpSettings";

	private static readonly ILogger Log = Logs.Get<AutoReplenishmentSettingsService>();

	private readonly SqliteRepository _rep;

	public AutoReplenishmentSettingsService(SqliteRepository rep)
	{
		_rep = rep;
	}

	public async Task<AutoReplenishmentSettings> GetAsync()
	{
		try
		{
			string json = await _rep.KeyValues.GetValue(StorageKey);
			if (string.IsNullOrWhiteSpace(json))
			{
				return new AutoReplenishmentSettings();
			}
			AutoReplenishmentSettings parsed = JsonConvert.DeserializeObject<AutoReplenishmentSettings>(json) ?? new AutoReplenishmentSettings();
			parsed.ThresholdRubles = ClampThreshold(parsed.ThresholdRubles);
			parsed.AmountRubles = ClampAmount(parsed.AmountRubles);
			parsed.PassPriceMultiplier = ClampMultiplier(parsed.PassPriceMultiplier);
			return parsed;
		}
		catch (Exception exception)
		{
			Log.Error(exception, "Failed to load AutoReplenishment.SbpSettings");
			return new AutoReplenishmentSettings();
		}
	}

	public async Task SaveAsync(AutoReplenishmentSettings settings)
	{
		AutoReplenishmentSettings clean = new AutoReplenishmentSettings
		{
			IsEnabled = settings?.IsEnabled == true,
			Mode = settings?.Mode ?? AutoReplenishmentMode.ByThreshold,
			ThresholdRubles = ClampThreshold(settings?.ThresholdRubles ?? 100),
			AmountRubles = ClampAmount(settings?.AmountRubles ?? 200),
			PassPriceMultiplier = ClampMultiplier(settings?.PassPriceMultiplier ?? 1)
		};
		string json = JsonConvert.SerializeObject(clean);
		await _rep.KeyValues.SetValue(StorageKey, json);
		Log.Debug($"Saved AutoReplenishment.SbpSettings: enabled={clean.IsEnabled}, mode={clean.Mode}, threshold={clean.ThresholdRubles}, amount={clean.AmountRubles}, mult={clean.PassPriceMultiplier}");
	}

	public static int ClampThreshold(int value)
	{
		if (value < 0)
		{
			return 0;
		}
		if (value > 10000)
		{
			return 10000;
		}
		return value;
	}

	public static int ClampAmount(int value)
	{
		if (value < 10)
		{
			return 10;
		}
		if (value > 3000)
		{
			return 3000;
		}
		return value;
	}

	public static int ClampMultiplier(int value)
	{
		if (value < 1)
		{
			return 1;
		}
		if (value > 10)
		{
			return 10;
		}
		return value;
	}
}
