using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NLog;
using TransportMobileClient.Services.QRCode;
using TransportMobileClient.Storage;
using TransportMobileClient.Utils;

namespace TransportMobileClient.ViewModels.Main;

public enum AutoUseActionType
{
	None,
	PayWithPass,
	PayFromAccount
}

public record AutoUseActionResult(AutoUseActionType ActionType, ActivePass Pass)
{
	public static AutoUseActionResult None() => new AutoUseActionResult(AutoUseActionType.None, null);

	public static AutoUseActionResult PayFromAccount() => new AutoUseActionResult(AutoUseActionType.PayFromAccount, null);

	public static AutoUseActionResult PayWithPass(ActivePass pass) => new AutoUseActionResult(AutoUseActionType.PayWithPass, pass);
}

public class AutoUsePassInteractor
{
	private const double DuplicateGuardSeconds = 20.0;

	private static readonly ILogger Log = Logs.Get<AutoUsePassInteractor>();

	private readonly SqliteRepository _rep;

	private readonly IUserDataStorage _userData;

	private readonly AutoUseSettingsService _settings;

	public AutoUsePassInteractor(SqliteRepository rep, IUserDataStorage userData, AutoUseSettingsService settings)
	{
		_rep = rep;
		_userData = userData;
		_settings = settings;
	}

	public async Task<AutoUseActionResult> DetermineActionAsync(Route route, RouteQr routeQr, decimal currentBalanceRubles, decimal ridePriceRubles)
	{
		if (route == null)
		{
			return AutoUseActionResult.None();
		}

		string phoneNumber = await _userData.GetVerifiedPhoneNumber();
		if (string.IsNullOrEmpty(phoneNumber))
		{
			return AutoUseActionResult.None();
		}

		Ticket lastTicket = await _rep.Tickets.GetLastTicket(phoneNumber);
		if (lastTicket != null)
		{
			if (lastTicket.State == 0 || lastTicket.State == 2)
			{
				Log.Debug($"AutoUse skipped: previous ticket {lastTicket.Id} is still processing (state={lastTicket.State})");
				return AutoUseActionResult.None();
			}

			double secondsSinceLast = (DateTimeOffset.Now - lastTicket.DateStart).TotalSeconds;
			if (!lastTicket.IsPassForBuying && secondsSinceLast >= -5.0 && secondsSinceLast <= DuplicateGuardSeconds)
			{
				bool sameVehicle = !string.IsNullOrEmpty(routeQr?.VehicleId)
					&& !string.IsNullOrEmpty(lastTicket.VehicleId)
					&& string.Equals(lastTicket.VehicleId, routeQr.VehicleId, StringComparison.OrdinalIgnoreCase);
				bool sameRoute = lastTicket.RouteId == route.RouteId
					|| (route.ParentRouteId.HasValue && lastTicket.RouteId == route.ParentRouteId.Value);
				if (sameVehicle || (string.IsNullOrEmpty(routeQr?.VehicleId) && sameRoute))
				{
					Log.Debug($"AutoUse skipped: duplicate ticket guard ({secondsSinceLast:F1}s <= {DuplicateGuardSeconds}s, vehicle={routeQr?.VehicleId}, routeId={route.RouteId})");
					return AutoUseActionResult.None();
				}
			}
		}

		List<AutoUsePriorityItem> items = await _settings.GetAllItemsAsync();
		List<AutoUsePriorityItem> enabledItems = items.Where((AutoUsePriorityItem x) => x.IsEnabled).ToList();
		if (enabledItems.Count == 0)
		{
			Log.Debug("AutoUse skipped: no enabled priority items");
			return AutoUseActionResult.None();
		}

		int baseRouteId = route.ParentRouteId ?? route.RouteId;
		List<Pass> allRoutePasses = await _rep.Passes.ByRoute(baseRouteId);
		List<ActivePass> activePasses = await _rep.ActivePasses.ByPhone(phoneNumber);
		GetPassesForPayment.PassesForPayment availableForRoute = GetPassesForPayment.Run(activePasses, allRoutePasses, DateTime.Now);

		foreach (AutoUsePriorityItem option in enabledItems)
		{
			if (option.Id == AutoUseSettingsService.AccountPaymentOptionId)
			{
				if (currentBalanceRubles >= ridePriceRubles && ridePriceRubles > 0m)
				{
					Log.Debug("AutoUse selected: PayFromAccount (balance is sufficient)");
					return AutoUseActionResult.PayFromAccount();
				}
				continue;
			}

			List<PassForPayment> matchingPasses = availableForRoute.Passes
				.Where((PassForPayment x) => x.Pass.Id == option.Id)
				.ToList();

			if (matchingPasses.Count > 0)
			{
				PassForPayment chosen = ChooseBestInstance(matchingPasses);
				Log.Debug($"AutoUse selected: PassId={chosen.Pass.Id} ActivePassId={chosen.ActivePass.Id} ({chosen.Pass.Description})");
				return AutoUseActionResult.PayWithPass(chosen.ActivePass);
			}
		}

		Log.Debug("AutoUse finished: no matching active pass or account option found");
		return AutoUseActionResult.None();
	}

	public async Task<bool> IsAccountPaymentEnabledAsync()
	{
		List<AutoUsePriorityItem> items = await _settings.GetAllItemsAsync();
		return items.Any((AutoUsePriorityItem x) => x.IsEnabled && x.Id == AutoUseSettingsService.AccountPaymentOptionId);
	}

	private static PassForPayment ChooseBestInstance(List<PassForPayment> instances)
	{
		PassForPayment activated = instances.FirstOrDefault((PassForPayment x) => x.Pass.IsDelayedActivation && x.ActivePass.EndDateTime.HasValue);
		if (activated != null)
		{
			return activated;
		}
		PassForPayment byDate = (from x in instances
			where x.Pass.IsByDate
			orderby x.ActivePass.EndDateTime descending
			select x).FirstOrDefault();
		if (byDate != null)
		{
			return byDate;
		}
		return (from x in instances
			orderby x.ActivePass.LastStatusDateTime
			select x).First();
	}
}
