using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TransportMobileClient.Storage;
using TransportMobileClient.Utils;

namespace TransportMobileClient.ViewModels;

public class LoadActivePassesInteractor : InteractorBase, ILoadActivePassesInteractor, IInteractorBase
{
	private readonly SqliteRepository _rep;

	private readonly IUserDataStorage _userData;

	public LoadActivePassesInteractor(SqliteRepository rep, IUserDataStorage userData)
	{
		_rep = rep;
		_userData = userData;
	}

	public Task<List<ActivePassRow>> Run()
	{
		return Task.Run(async () =>
		{
			string phoneNumber = await _userData.GetVerifiedPhoneNumber();
			return await CreateRows(await _rep.ActivePasses.ByPhone(phoneNumber));
		});
	}

	public Task<List<ActivePassRow>> Run(int routeId)
	{
		return Task.Run(async () =>
		{
			List<Pass> allRoutePasses = await _rep.Passes.ByRoute(routeId);
			if (allRoutePasses.Count == 0)
			{
				return new List<ActivePassRow>();
			}
			string phoneNumber = await _userData.GetVerifiedPhoneNumber();
			GetPassesForPayment.PassesForPayment passesForPayment = GetPassesForPayment.Run(await _rep.ActivePasses.ByPhone(phoneNumber), allRoutePasses, DateTime.Now);
			return await CreateRows(passesForPayment.Passes.Select((PassForPayment x) => x.ActivePass));
		});
	}

	private async Task<List<ActivePassRow>> CreateRows(IEnumerable<ActivePass> allActivePasses)
	{
		List<ActivePassRow> outRows = new List<ActivePassRow>();
		foreach (ActivePass allActivePass in allActivePasses)
		{
			ActivePassRow activePassRow = await CreateRowIfNeeded(allActivePass);
			if (activePassRow != null)
			{
				outRows.Add(activePassRow);
			}
		}
		return outRows;
	}

	private async Task<ActivePassRow> CreateRowIfNeeded(ActivePass activePass)
	{
		Pass pass = await _rep.Passes.ById(activePass.LongTicketTypeId);
		if (pass == null)
		{
			return null;
		}
		List<Route> list = await _rep.Passes.AllowedRoutes(pass.Id);
		if (list.Count == 0)
		{
			return null;
		}
		int regionId = list.First().RegionId;
		return NewRow(pass, activePass, list, regionId);
	}

	private static ActivePassRow NewRow(Pass pass, ActivePass activePass, IEnumerable<Route> allowedRoutes, int regionId)
	{
		return new ActivePassRow(activePass, pass.Description + " - " + pass.Price.Formatted() + "₽", activePass.LastStatusDateTime.ToLocalTime(), $"{regionId} - {RegionMap.GetNameById(regionId)}", string.Join(", ", allowedRoutes.Select((Route x) => $"№{x.Number}{x.Letter}")), activePass.RemainingTravelCount, pass.Description, pass.Price, RegionMap.GetNameById(regionId), pass.TravelCount, pass.IsByDate, pass.IsDelayedActivation, pass.ExtendedDescription, GetBeginDate(pass, activePass).ToLocalTime(), activePass.EndDateTime?.ToLocalTime());
	}

	private static DateTimeOffset GetBeginDate(Pass pass, ActivePass activePass)
	{
		if (pass.IsDelayedActivation)
		{
			return activePass.DateFirstUse ?? activePass.DateAdded;
		}
		return activePass.DateAdded;
	}
}
