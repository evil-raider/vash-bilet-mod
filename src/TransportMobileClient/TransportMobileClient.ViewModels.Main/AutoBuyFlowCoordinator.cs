using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NLog;
using TransportMobileClient.Storage;
using TransportMobileClient.Utils;

namespace TransportMobileClient.ViewModels.Main;

public class AutoBuyFlowCoordinator
{
	private enum FlowState
	{
		Idle,
		WaitingForReplenishment,
		WaitingForBoughtPass
	}

	private static readonly ILogger Log = Logs.Get<AutoBuyFlowCoordinator>();

	private static readonly TimeSpan ReplenishmentTtl = TimeSpan.FromMinutes(5);

	private static readonly TimeSpan BoughtPassTtl = TimeSpan.FromMinutes(2);

	private readonly SqliteRepository _rep;

	private readonly IUserDataStorage _userData;

	private readonly IApp _app;

	private readonly AutoBuySettingsService _autoBuySettings;

	private readonly AutoReplenishmentSettingsService _autoReplenishmentSettings;

	private readonly AutoReplenishmentInteractor _autoReplenishmentInteractor;

	private FlowState _state = FlowState.Idle;

	private RouteState _cachedRouteState;

	private Pass _passToBuy;

	private DateTime _stateSetUtc = DateTime.MinValue;

	private bool _resuming;

	public string LastNotice { get; private set; }

	public bool HasPendingReplenishment => _state == FlowState.WaitingForReplenishment && (DateTime.UtcNow - _stateSetUtc) <= ReplenishmentTtl;

	public bool HasPendingBoughtPass => _state == FlowState.WaitingForBoughtPass && (DateTime.UtcNow - _stateSetUtc) <= BoughtPassTtl;

	public AutoBuyFlowCoordinator(
		SqliteRepository rep,
		IUserDataStorage userData,
		IApp app,
		AutoBuySettingsService autoBuySettings,
		AutoReplenishmentSettingsService autoReplenishmentSettings,
		AutoReplenishmentInteractor autoReplenishmentInteractor)
	{
		_rep = rep;
		_userData = userData;
		_app = app;
		_autoBuySettings = autoBuySettings;
		_autoReplenishmentSettings = autoReplenishmentSettings;
		_autoReplenishmentInteractor = autoReplenishmentInteractor;
	}

	public void Clear()
	{
		_state = FlowState.Idle;
		_cachedRouteState = null;
		_passToBuy = null;
		_stateSetUtc = DateTime.MinValue;
	}

	public async Task<Pass> FindPassToAutoBuyAsync(Route route)
	{
		if (route == null)
		{
			return null;
		}
		List<AutoUsePriorityItem> items = await _autoBuySettings.GetAllItemsAsync();
		List<AutoUsePriorityItem> enabled = items.Where((AutoUsePriorityItem x) => x.IsEnabled).ToList();
		if (enabled.Count == 0)
		{
			return null;
		}

		int baseRouteId = route.ParentRouteId ?? route.RouteId;
		List<Pass> routePasses = PassVersionFilter.Invoke(await _rep.Passes.ByRoute(baseRouteId), _app.VersionName).ToList();
		Dictionary<int, Pass> byId = routePasses.ToDictionary((Pass p) => p.Id);

		foreach (AutoUsePriorityItem item in enabled)
		{
			if (byId.TryGetValue(item.Id, out Pass pass))
			{
				Log.Debug($"AutoBuy matched pass: Id={pass.Id} ({pass.Description}), Price={pass.Price}");
				return pass;
			}
		}

		return null;
	}

	public async Task<bool> StartAutoBuyForRouteAsync(RouteState routeState, Pass passToBuy, decimal currentBalanceRubles, Func<RouteState, Pass, Task> buyPassAction)
	{
		LastNotice = null;
		if (routeState?.Route == null || passToBuy == null)
		{
			return false;
		}

		if (currentBalanceRubles >= passToBuy.Price)
		{
			Log.Debug($"AutoBuy: sufficient balance ({currentBalanceRubles} >= {passToBuy.Price}), buying pass {passToBuy.Id} directly");
			_cachedRouteState = routeState;
			_passToBuy = passToBuy;
			_state = FlowState.WaitingForBoughtPass;
			_stateSetUtc = DateTime.UtcNow;
			await buyPassAction(routeState, passToBuy);
			return true;
		}

		AutoReplenishmentSettings repSettings = await _autoReplenishmentSettings.GetAsync();
		if (repSettings.IsEnabled)
		{
			if (passToBuy.Price - currentBalanceRubles > 3000m && !IsDirectPayment.ForPassBuying(passToBuy, currentBalanceRubles))
			{
				LastNotice = "Автопополнение: нужная сумма превышает лимит СБП 3000 ₽";
				Log.Warn($"AutoBuy: required top-up exceeds SBP limit (price={passToBuy.Price}, balance={currentBalanceRubles})");
				Clear();
				return false;
			}
			int topUpAmount = ComputeTopUpAmountRubles(repSettings, passToBuy.Price, currentBalanceRubles);
			Log.Debug($"AutoBuy: insufficient balance ({currentBalanceRubles} < {passToBuy.Price}), triggering 1-tap SBP top-up for {topUpAmount} RUB (mode={repSettings.Mode})");
			_cachedRouteState = routeState;
			_passToBuy = passToBuy;
			_state = FlowState.WaitingForReplenishment;
			_stateSetUtc = DateTime.UtcNow;

			bool opened = await _autoReplenishmentInteractor.TryTriggerIfNeededAsync(currentBalanceRubles, overrideAmountRubles: topUpAmount);
			if (!opened)
			{
				Clear();
				return false;
			}
			return true;
		}

		// Auto-replenishment is disabled: if direct SBP pass purchase is supported, trigger it and wait for pass
		if (IsDirectPayment.ForPassBuying(passToBuy, currentBalanceRubles))
		{
			Log.Debug($"AutoBuy: triggering direct SBP purchase for pass {passToBuy.Id}");
			_cachedRouteState = routeState;
			_passToBuy = passToBuy;
			_state = FlowState.WaitingForBoughtPass;
			_stateSetUtc = DateTime.UtcNow;
			await buyPassAction(routeState, passToBuy);
			return true;
		}

		return false;
	}

	public async Task<bool> TryResumeAfterBalanceUpdateAsync(decimal currentBalanceRubles, Func<RouteState, Pass, Task> buyPassAction)
	{
		if (_resuming || _state != FlowState.WaitingForReplenishment)
		{
			return false;
		}
		if ((DateTime.UtcNow - _stateSetUtc) > ReplenishmentTtl || _cachedRouteState?.Route == null || _passToBuy == null)
		{
			Log.Debug("AutoBuy: pending replenishment expired, clearing");
			Clear();
			return false;
		}
		if (currentBalanceRubles < _passToBuy.Price)
		{
			return false;
		}

		_resuming = true;
		try
		{
			RouteState routeState = _cachedRouteState;
			Pass passToBuy = _passToBuy;
			_state = FlowState.WaitingForBoughtPass;
			_stateSetUtc = DateTime.UtcNow;
			Log.Debug($"AutoBuy: balance replenished ({currentBalanceRubles} >= {passToBuy.Price}), resuming pass purchase {passToBuy.Id}");
			await buyPassAction(routeState, passToBuy);
			return true;
		}
		catch (Exception exception)
		{
			Log.Error(exception, "AutoBuy: failed to resume pass purchase after replenishment");
			Clear();
			return false;
		}
		finally
		{
			_resuming = false;
		}
	}

	public async Task<bool> TryResumeAfterPassBoughtAsync(Func<RouteState, ActivePass, Task> payWithPassAction)
	{
		if (_resuming || _state != FlowState.WaitingForBoughtPass)
		{
			return false;
		}
		if ((DateTime.UtcNow - _stateSetUtc) > BoughtPassTtl || _cachedRouteState?.Route == null || _passToBuy == null)
		{
			Log.Debug("AutoBuy: pending bought-pass wait expired, clearing");
			Clear();
			return false;
		}

		string phoneNumber = await _userData.GetVerifiedPhoneNumber();
		if (string.IsNullOrEmpty(phoneNumber))
		{
			return false;
		}

		Route route = _cachedRouteState.Route;
		int baseRouteId = route.ParentRouteId ?? route.RouteId;
		List<Pass> routePasses = await _rep.Passes.ByRoute(baseRouteId);
		List<ActivePass> activePasses = await _rep.ActivePasses.ByPhone(phoneNumber);
		GetPassesForPayment.PassesForPayment available = GetPassesForPayment.Run(activePasses, routePasses, DateTime.Now);
		PassForPayment bought = available.Passes.FirstOrDefault((PassForPayment x) => x.Pass.Id == _passToBuy.Id);
		if (bought?.ActivePass == null)
		{
			return false;
		}

		_resuming = true;
		try
		{
			RouteState routeState = _cachedRouteState;
			ActivePass activePass = bought.ActivePass;
			int boughtPassId = bought.Pass.Id;
			// Clear state BEFORE executing payment so it can never fire twice
			Clear();
			Log.Debug($"AutoBuy: bought pass {boughtPassId} (ActivePassId={activePass.Id}) confirmed, applying cached QR route {routeState.Route.RouteId}");
			await payWithPassAction(routeState, activePass);
			return true;
		}
		catch (Exception exception)
		{
			Log.Error(exception, "AutoBuy: failed to pay with newly bought pass");
			Clear();
			return false;
		}
		finally
		{
			_resuming = false;
		}
	}

	public static int ComputeTopUpAmountRubles(AutoReplenishmentSettings settings, decimal passPrice, decimal currentBalanceRubles)
	{
		decimal minNeeded = Math.Max(0m, passPrice - currentBalanceRubles);
		if (settings.Mode == AutoReplenishmentMode.ToPassPriceMultiple)
		{
			int mult = AutoReplenishmentSettingsService.ClampMultiplier(settings.PassPriceMultiplier);
			decimal targetBalance = passPrice * mult;
			decimal diff = Math.Max(minNeeded, targetBalance - currentBalanceRubles);
			int rubles = (int)Math.Ceiling(diff);
			return AutoReplenishmentSettingsService.ClampAmount(rubles);
		}
		int neededRubles = (int)Math.Ceiling(minNeeded);
		int chosen = Math.Max(settings.AmountRubles, neededRubles);
		return AutoReplenishmentSettingsService.ClampAmount(chosen);
	}
}
