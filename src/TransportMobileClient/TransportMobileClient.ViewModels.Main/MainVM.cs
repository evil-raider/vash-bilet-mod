using System;
using System.Threading.Tasks;
using System.Windows.Input;
using NLog;
using Prism.AppModel;
using Prism.Navigation;
using TransportMobileClient.Events;
using TransportMobileClient.Features.Registration;
using TransportMobileClient.Services;
using TransportMobileClient.Storage;
using TransportMobileClient.Utils;

namespace TransportMobileClient.ViewModels.Main;

public class MainVM : ViewModelBase, INavigatedAware, IDestructible, IInitializeAsync, IPageLifecycleAware
{
	private static readonly ILogger Log = Logs.Get<MainVM>();

	private readonly IUserDataStorage _userData;

	private readonly IKeyboard _keyboard;

	private readonly GetPassForBuyingInteractor _getPassForBuyingInteractor;

	private readonly IGetPassForPaymentInteractor _getPassForPaymentInteractor;

	private readonly IRegistrationInteractor _registrationInteractor;

	private readonly SqliteRepository _rep;

	private readonly AutoReplenishmentInteractor _autoReplenishmentInteractor;

	private readonly AutoBuyFlowCoordinator _autoBuyFlow;

	private readonly MainVMOnNavigatedTo _mainVmOnNavigatedTo;

	private readonly SubscriptionList _subscriptions;

	private Pass _passForBuying;

	private PassForPaymentSearchResult _passForPaymentSearchResult;

	private bool _isNavigatedFrom;

	private bool _isLastSeparatorVisible;

	private bool _isLastTicketVisible;

	private bool _isBuyPassVisible;

	private bool _shouldChooseRegion;

	private bool _canShowCardReplenishment;

	public MainBalanceVM BalanceVM { get; }

	public MainLastTicketVM LastTicketVM { get; }

	public MainBuyPassVM BuyPassVM { get; }

	public MainRouteVM RouteVM { get; }

	public bool IsLastSeparatorVisible
	{
		get
		{
			return _isLastSeparatorVisible;
		}
		private set
		{
			SetProperty(ref _isLastSeparatorVisible, value, "IsLastSeparatorVisible");
		}
	}

	public bool IsLastTicketVisible
	{
		get
		{
			return _isLastTicketVisible;
		}
		private set
		{
			SetProperty(ref _isLastTicketVisible, value, "IsLastTicketVisible");
		}
	}

	public bool IsBuyPassVisible
	{
		get
		{
			return _isBuyPassVisible;
		}
		private set
		{
			SetProperty(ref _isBuyPassVisible, value, "IsBuyPassVisible");
		}
	}

	public bool CanShowCardReplenishment
	{
		get
		{
			return _canShowCardReplenishment;
		}
		set
		{
			SetProperty(ref _canShowCardReplenishment, value, "CanShowCardReplenishment");
		}
	}

	public ICommand ShowCardReplenishmentCmd => new DelegateCommandAsync(ShowCardReplenishment);

	public MainVM(CommonServices commonServices, MainBalanceVM balanceVM, MainLastTicketVM lastTicketVM, MainBuyPassVM buyPassVM, MainRouteVM routeVM, IUserDataStorage userData, IKeyboard keyboard, GetPassForBuyingInteractor getPassForBuyingInteractor, IGetPassForPaymentInteractor getPassForPaymentInteractor, IRegistrationInteractor registrationInteractor, SqliteRepository rep, AutoReplenishmentInteractor autoReplenishmentInteractor, AutoBuyFlowCoordinator autoBuyFlow)
		: base(commonServices)
	{
		BalanceVM = balanceVM;
		BalanceVM.SetParentBusyVM(Busy);
		LastTicketVM = lastTicketVM;
		LastTicketVM.SetParentBusyVM(Busy);
		LastTicketVM.IsVisibleChanged += OnLastTicketOrBuyPassVisibleChanged;
		BuyPassVM = buyPassVM;
		BuyPassVM.SetParentBusyVM(Busy);
		BuyPassVM.IsVisibleChanged += OnLastTicketOrBuyPassVisibleChanged;
		RouteVM = routeVM;
		RouteVM.SetParentBusyVM(Busy);
		RouteVM.ParentUpdateBalanceAndLastTicketRequested += UpdateBalanceAndLastTicket;
		RouteVM.RouteStateChanged += OnRouteStateChanged;
		_userData = userData;
		_keyboard = keyboard;
		_getPassForBuyingInteractor = getPassForBuyingInteractor;
		_getPassForPaymentInteractor = getPassForPaymentInteractor;
		_registrationInteractor = registrationInteractor;
		_rep = rep;
		_autoReplenishmentInteractor = autoReplenishmentInteractor;
		_autoBuyFlow = autoBuyFlow;
		_mainVmOnNavigatedTo = new MainVMOnNavigatedTo(RouteVM, UpdateAll);
		_subscriptions = SubscriptionList.New(Events.SubscribeUI<BalanceUpdatedEvent>(OnBalanceUpdated), Events.SubscribeUI<TicketConfirmedEvent>(OnTicketConfirmed), Events.SubscribeUI<TicketCancelledEvent>(OnTicketCancelled), Events.SubscribeUI<ActivePassesUpdated>(OnActivePassesUpdated), Events.SubscribeUI<ActiveSbpSubscriptionsUpdated>(OnActiveSbpSubscriptionsUpdated), Events.SubscribeUI<SavedRegionIdUpdated>(OnSavedRegionIdUpdated), Events.SubscribeUI<AppSleptEvent>(OnAppSlept), Events.SubscribeUI<AppResumedEvent>(OnAppResumed));
		_keyboard.HideKeyboard();
		Diag.Write("Main", $"ctor MainVM#{Diag.Id(this):X} RouteVM#{Diag.Id(RouteVM):X}");
	}

	public void Destroy()
	{
		Diag.Write("Main", $"Destroy MainVM#{Diag.Id(this):X} nav={Diag.NavStack()}");
		RouteVM.SetPageActive(false);
		RouteVM.RequestDisposeMiniScanner();
		_subscriptions.RemoveAll();
	}

	public void OnNavigatedFrom(INavigationParameters parameters)
	{
		Diag.Write("Main", $"OnNavigatedFrom MainVM#{Diag.Id(this):X} mode={parameters?.GetNavigationMode()} keys=[{string.Join(",", parameters?.Keys ?? System.Array.Empty<string>())}] nav={Diag.NavStack()}");
		_isNavigatedFrom = true;
		RouteVM.SetPageActive(false);
	}

	public async void OnNavigatedTo(INavigationParameters parameters)
	{
		try
		{
			bool isMainCurrent = Diag.IsMainPageCurrent();
			Diag.Write("Main", $"OnNavigatedTo MainVM#{Diag.Id(this):X} mode={parameters?.GetNavigationMode()} mainCurrent={isMainCurrent} keys=[{string.Join(",", parameters?.Keys ?? System.Array.Empty<string>())}] routeVisible={RouteVM.IsRouteVisible} shouldChooseRegion={_shouldChooseRegion} busy={IsBusy} nav={Diag.NavStack()}");
			if (isMainCurrent)
			{
				_isNavigatedFrom = false;
				if (!RouteVM.IsRouteVisible && !_shouldChooseRegion)
				{
					RouteVM.SetPageActive(true);
					await RouteVM.StartMiniScannerIfReadyAsync();
				}
			}
			await _mainVmOnNavigatedTo.Invoke(parameters);
			if (isMainCurrent && !_isNavigatedFrom && !_shouldChooseRegion)
			{
				if (await TryResumePendingAutoBuyAsync())
				{
					return;
				}
				if (!RouteVM.IsRouteVisible)
				{
					RouteVM.SetPageActive(true);
					await RouteVM.StartMiniScannerIfReadyAsync();
					await TryAutoReplenishIfNeededAsync();
				}
			}
		}
		catch (Exception exception)
		{
			Log.Error(exception, "Ошибка OnNavigatedTo");
		}
	}

	private async Task<bool> TryResumePendingAutoBuyAsync(bool ignoreBusy = false)
	{
		if (_isNavigatedFrom || _shouldChooseRegion || (IsBusy && !ignoreBusy))
		{
			return false;
		}
		if (_autoBuyFlow.HasPendingBoughtPass)
		{
			if (await _autoBuyFlow.TryResumeAfterPassBoughtAsync(RouteVM.PayWithCachedRouteAndPassAsync))
			{
				return true;
			}
		}
		if (_autoBuyFlow.HasPendingReplenishment)
		{
			if (await _autoBuyFlow.TryResumeAfterBalanceUpdateAsync(BalanceVM.Balance, RouteVM.BuyPassForRouteAsync))
			{
				return true;
			}
		}
		return false;
	}

	private async Task TryAutoReplenishIfNeededAsync()
	{
		if (_isNavigatedFrom || _shouldChooseRegion || RouteVM.IsRouteVisible || IsBusy)
		{
			return;
		}
		if (_autoBuyFlow.HasPendingReplenishment || _autoBuyFlow.HasPendingBoughtPass)
		{
			return;
		}
		await _autoReplenishmentInteractor.TryTriggerIfNeededAsync(BalanceVM.Balance);
	}

	private void OnAppSlept(AppSleptEvent ev)
	{
		Diag.Write("Main", $"AppSlept MainVM#{Diag.Id(this):X} nav={Diag.NavStack()}");
		RouteVM.StopMiniScanner();
	}

	private async Task<bool> WaitForReplenishmentAsync()
	{
		await Busy.Show("Проверка пополнения СБП...");
		try
		{
			for (int i = 0; i < 8; i++)
			{
				if (_isNavigatedFrom || !_autoBuyFlow.HasPendingReplenishment)
				{
					break;
				}
				Events.Publish<BalanceUpdateRequired>();
				await Task.Delay(1500);
				await UpdateBalanceAndLastTicket();
				if (await TryResumePendingAutoBuyAsync(ignoreBusy: true))
				{
					return true;
				}
			}
		}
		finally
		{
			await Busy.Hide();
		}
		return false;
	}

	private async void OnAppResumed(AppResumedEvent ev)
	{
		try
		{
			Diag.Write("Main", $"AppResumed MainVM#{Diag.Id(this):X} navigatedFrom={_isNavigatedFrom} shouldChooseRegion={_shouldChooseRegion} routeVisible={RouteVM.IsRouteVisible} busy={IsBusy} nav={Diag.NavStack()}");
			if (!_isNavigatedFrom && !_shouldChooseRegion)
			{
				if (_autoBuyFlow.HasPendingReplenishment && !IsBusy)
				{
					if (await WaitForReplenishmentAsync())
					{
						return;
					}
				}
				await UpdateBalanceAndLastTicket();
				if (await TryResumePendingAutoBuyAsync())
				{
					return;
				}
				if (!RouteVM.IsRouteVisible)
				{
					RouteVM.SetPageActive(true);
					await RouteVM.StartMiniScannerIfReadyAsync();
				}
			}
		}
		catch (Exception exception)
		{
			Log.Error(exception, "Ошибка возобновления мини-сканера");
		}
	}

	private async void OnBalanceUpdated(BalanceUpdatedEvent ev)
	{
		try
		{
			Log.Debug("OnBalanceUpdated()");
			await UpdateBalanceAndLastTicket();
			Log.Debug($"Рассчитанный баланс после обновления баланса от сервера: {BalanceVM.Balance}");
			if (await TryResumePendingAutoBuyAsync())
			{
				return;
			}
			await TryAutoReplenishIfNeededAsync();
		}
		catch (Exception exception)
		{
			Log.Error(exception, "Ошибка обработки события обновления баланса");
		}
	}

	private async void OnTicketConfirmed(TicketConfirmedEvent ev)
	{
		_ = 1;
		try
		{
			Log.Debug("OnTicketConfirmed()");
			await UpdateBalanceAndLastTicket();
			await UpdatePassAndLastTicket();
			Events.Publish<ForceActivePassesUpdate>();
			Log.Debug($"Рассчитанный баланс после подтверждения билета от сервера: {BalanceVM.Balance}");
			await TryAutoReplenishIfNeededAsync();
		}
		catch (Exception exception)
		{
			Log.Error(exception, "Ошибка обработки события подтверждения билета");
		}
	}

	private async void OnTicketCancelled(TicketCancelledEvent ev)
	{
		_ = 1;
		try
		{
			Log.Debug("OnTicketCancelled()");
			if (ev?.Ticket?.IsPassForBuying == true)
			{
				_autoBuyFlow.Clear();
			}
			await UpdateBalanceAndLastTicket();
			await UpdatePassAndLastTicket();
			Log.Debug($"Рассчитанный баланс после отмены билета: {BalanceVM.Balance}");
		}
		catch (Exception exception)
		{
			Log.Error(exception, "Ошибка обработки события отмены билета");
		}
	}

	private async void OnActivePassesUpdated(object dummy)
	{
		_ = 1;
		try
		{
			Log.Debug("OnActivePassesUpdated()");
			await UpdatePassAndLastTicket();
			if (!_isNavigatedFrom)
			{
				if (await TryResumePendingAutoBuyAsync())
				{
					return;
				}
				Log.Debug("OnActivePassesUpdated(): RouteVM.SelectSubRouteIfNeeded()");
				await RouteVM.SelectSubRouteIfNeeded();
			}
		}
		catch (Exception exception)
		{
			Log.Error(exception, "Ошибка обработки события обновления активного билета из дб-кеша");
		}
	}

	private async void OnActiveSbpSubscriptionsUpdated(object dummy)
	{
		try
		{
			Log.Debug("OnActiveSbpSubscriptionsUpdated()");
			if (RouteVM.IsRouteSelected())
			{
				await BalanceVM.UpdateSbpSubscription();
			}
		}
		catch (Exception exception)
		{
			Log.Error(exception, "Ошибка обработки события обновления активной СБП-подписки из дб-кеша");
		}
	}

	private async void OnSavedRegionIdUpdated(SavedRegionIdUpdated ev)
	{
		_ = 2;
		try
		{
			Log.Debug("OnSavedRegionIdUpdated()");
			await UpdateBalanceAndLastTicket();
			await UpdatePassAndLastTicket();
			CanShowCardReplenishment = await _userData.CanReplenishCards();
		}
		catch (Exception exception)
		{
			Log.Error(exception, "Ошибка обработки события смены региона");
		}
	}

	private Task OnRouteStateChanged()
	{
		Log.Debug("OnRouteStateChanged()");
		return UpdateAll();
	}

	private void OnLastTicketOrBuyPassVisibleChanged()
	{
		IsLastTicketVisible = LastTicketVM.IsVisible;
		IsBuyPassVisible = BuyPassVM.IsVisible;
		IsLastSeparatorVisible = IsLastTicketVisible || IsBuyPassVisible;
	}

	private async Task UpdateBalanceAndLastTicket()
	{
		Log.Debug("UpdateBalanceAndLastTicket()");
		string phoneNumber = await _userData.GetVerifiedPhoneNumber();
		await UpdateBalance(phoneNumber);
		await UpdateLastTicket(phoneNumber);
	}

	private Task UpdateBalance(string phoneNumber)
	{
		Log.Debug("UpdateBalance()");
		return BalanceVM.Update(phoneNumber, RouteVM.IsRouteSelected(), RouteVM.Amount, 0);
	}

	private Task UpdateLastTicket(string phoneNumber)
	{
		Log.Debug("UpdateLastTicket()");
		return LastTicketVM.Update(phoneNumber);
	}

	private async Task UpdatePassAndLastTicket()
	{
		Log.Debug("UpdatePassAndLastTicket()");
		await UpdateLastTicket(await _userData.GetVerifiedPhoneNumber());
		await UpdatePass(LastTicketVM.LastTicket);
		await Update();
	}

	private async Task UpdatePass(Ticket lastTicket)
	{
		Log.Debug("UpdatePass()");
		if (!RouteVM.IsRouteSelected())
		{
			_passForBuying = null;
			_passForPaymentSearchResult = null;
		}
		else
		{
			Route route = State.MainVM.Route;
			int routeId = route.ParentRouteId ?? route.RouteId;
			_passForPaymentSearchResult = await _getPassForPaymentInteractor.Run(routeId);
			Log.Debug($"Pass for payment search result: {_passForPaymentSearchResult}");
			_passForBuying = await _getPassForBuyingInteractor.Run(routeId, lastTicket, _passForPaymentSearchResult != null);
			Log.Debug((_passForBuying != null) ? $"Pass for buying found: {_passForBuying}" : "Pass for buying NOT found");
		}
		BuyPassVM.SetPassForBuying(_passForBuying);
		RouteVM.SetPassForPayment(_passForPaymentSearchResult);
	}

	private async Task Update()
	{
		Log.Debug("Update()");
		BuyPassVM.Update();
		await RouteVM.Update(LastTicketVM.IsVisible, LastTicketVM.LastPaymentTicket, _passForPaymentSearchResult);
		BalanceVM.UpdateCanBuyTicket(RouteVM.IsRouteSelected(), RouteVM.Amount);
		RouteVM.Update(BalanceVM.CanBuyTicket);
		BuyPassVM.Update(BalanceVM.Balance);
	}

	private async Task UpdateAll()
	{
		Log.Debug("UpdateAll()");
		string phoneNumber = await _userData.GetVerifiedPhoneNumber();
		await UpdateBalance(phoneNumber);
		await UpdateLastTicket(phoneNumber);
		await UpdatePass(LastTicketVM.LastTicket);
		await Update();
	}

	public async Task InitializeAsync(INavigationParameters parameters)
	{
		_shouldChooseRegion = parameters.GetValue<bool>("ShowChooseRegion");
		CanShowCardReplenishment = await _userData.CanReplenishCards();
	}

	public async void OnAppearing()
	{
		try
		{
			Diag.Write("Main", $"OnAppearing MainVM#{Diag.Id(this):X} navigatedFrom={_isNavigatedFrom} routeVisible={RouteVM.IsRouteVisible} busy={IsBusy} nav={Diag.NavStack()}");
			_keyboard.HideKeyboard();
			await OnAppearingAsync();
		}
		catch (Exception exception)
		{
			Log.Error(exception, "Ошибка OnAppearing");
		}
	}

	public async Task OnAppearingAsync()
	{
		if (_shouldChooseRegion)
		{
			_shouldChooseRegion = false;
			string phoneNumber = await _userData.GetVerifiedPhoneNumber();
			await _registrationInteractor.TryChooseRegion(phoneNumber);
		}
		if (!_isNavigatedFrom && !RouteVM.IsRouteVisible && Diag.IsMainPageCurrent())
		{
			RouteVM.SetPageActive(true);
			await RouteVM.StartMiniScannerIfReadyAsync();
		}
	}

	public void OnDisappearing()
	{
		Diag.Write("Main", $"OnDisappearing MainVM#{Diag.Id(this):X} nav={Diag.NavStack()}");
		RouteVM.SetPageActive(false);
	}

	private Task ShowCardReplenishment()
	{
		return Busy.Run(async () =>
		{
			string phoneNumber = await _userData.GetVerifiedPhoneNumber();
			CardIncrement cardIncrement = await _rep.CardIncrements.GetLastCardIncrement(phoneNumber);
			if ((object)cardIncrement == null || !cardIncrement.IsProcessing())
			{
				await Navigation.ShowCardReplenishment(fromMenu: false);
			}
			else
			{
				await Navigation.ShowCardIncrementNextInStack(cardIncrement, TicketVmActionOnConfirmation.None, fromMenu: false);
			}
		}, (Exception ex) =>
		{
			Log.Error(ex, "Ошибка перехода на экран с пополнением карты");
		});
	}
}
