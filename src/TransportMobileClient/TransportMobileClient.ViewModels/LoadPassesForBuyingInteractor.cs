using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NLog;
using TransportMobileClient.Storage;
using TransportMobileClient.Utils;

namespace TransportMobileClient.ViewModels;

public class LoadPassesForBuyingInteractor : InteractorBase, ILoadPassesForBuyingInteractor, IInteractorBase
{
	private static readonly ILogger Log = Logs.Get<LoadPassesForBuyingInteractor>();

	private readonly SqliteRepository _rep;

	private readonly IApp _app;

	private readonly IUserDataStorage _userData;

	public LoadPassesForBuyingInteractor(SqliteRepository rep, IApp app, IUserDataStorage userData)
	{
		_rep = rep;
		_app = app;
		_userData = userData;
	}

	public Task<List<PassForBuyingRow>> Run(Func<PassForBuyingRow, Task> onBuyPass)
	{
		return Task.Run(async () =>
		{
			IEnumerable<Pass> passes = PassVersionFilter.Invoke(await _rep.Passes.All(), _app.VersionName);
			return await CreateRows(passes, onBuyPass);
		});
	}

	private async Task<List<PassForBuyingRow>> CreateRows(IEnumerable<Pass> passes, Func<PassForBuyingRow, Task> onBuyPass)
	{
		string phoneNumber = await _userData.GetVerifiedPhoneNumber();
		decimal balance = await _userData.GetWalletBalance(phoneNumber);
		DateTimeOffset now = DateTimeOffset.Now;
		List<PassForBuyingRow> outRows = new List<PassForBuyingRow>();
		foreach (Pass pass in passes)
		{
			PassForBuyingRow passForBuyingRow = await CreateRowIfNeeded(pass, onBuyPass, now, balance);
			if (passForBuyingRow != null)
			{
				outRows.Add(passForBuyingRow);
			}
		}
		return outRows;
	}

	private async Task<PassForBuyingRow> CreateRowIfNeeded(Pass pass, Func<PassForBuyingRow, Task> onBuyPass, DateTimeOffset now, decimal balance)
	{
		List<Route> list = await _rep.Passes.AllowedRoutes(pass.Id);
		if (list.Count == 0)
		{
			return null;
		}
		int regionId = list.First().RegionId;
		bool isDirectPayment = IsDirectPayment.ForPassBuying(pass, balance);
		PassForBuyingRow passForBuyingRow = NewRow(pass, list, regionId, now, onBuyPass, isDirectPayment);
		Log.Debug(passForBuyingRow.ToString());
		return passForBuyingRow;
	}

	private static PassForBuyingRow NewRow(Pass pass, IEnumerable<Route> allowedRoutes, int regionId, DateTimeOffset now, Func<PassForBuyingRow, Task> onBuyPass, bool isDirectPayment)
	{
		return new PassForBuyingRow(pass, pass.Description + " - " + pass.Price.Formatted() + "₽", $"{regionId} - {RegionMap.GetNameById(regionId)}", string.Join(", ", allowedRoutes.Select((Route x) => $"№{x.Number}{x.Letter}")), pass.Price, regionId, pass.Description, onBuyPass, pass.IsByDate, now, pass.CalculateEndDate(now), pass.ExtendedDescription, isDirectPayment);
	}
}
