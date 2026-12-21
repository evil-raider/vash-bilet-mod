using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using NLog;
using TransportMobileClient.Services.QRCode;
using TransportMobileClient.Storage;
using TransportMobileClient.Utils;
using Xamarin.Essentials;

namespace TransportMobileClient.ViewModels.Main;

public class MainRouteVM : ViewModelBase
{
	private static readonly ILogger Log = Logs.Get<MainRouteVM>();

	internal const string PayDefaultText = "Оплатить проезд";

	internal const string PayAgainText = "Оплатить ещё раз";

	internal const string PayWithPassDefaultText = "Использовать проездной";

	internal const string PayWithPassAgainText = "Проездной ещё раз";

	private readonly MainPayInteractor _payInteractor;

	private readonly MainSelectRouteManuallyInteractor _selectRouteManuallyInteractor;

	private readonly MainSelectRouteByQrCodeInteractor _selectRouteByQrCodeInteractor;

	private readonly MainSelectSubRouteInteractor _selectSubRouteInteractor;

	private readonly MainPayTypeSelectionVisibility _payTypeSelectionVisibility;

	private readonly AutoUsePassInteractor _autoUsePassInteractor;

	private readonly AutoBuyFlowCoordinator _autoBuyFlow;

	private readonly IMainBuyPassInteractor _buyPassInteractor;

	private readonly IUserDataStorage _userData;

	private readonly IDevice _device;

	private bool _canBuyTicket = true;

	private bool _isMiniScannerActive;

	private bool _isPageActive;

	private bool _cameraPermissionRequested;

	private bool _pendingAutoUseAfterQr;

	private bool _isRouteVisible;

	private string _routeInfo;

	private decimal _amount;

	private int _passLeftTrips;

	private DateTimeOffset _passEndTime;

	private bool _passIsByDate;

	private string _payText;

	private string _payWithPassText;

	private bool _isPayVisible;

	private bool _isPayWithPassVisible;

	private bool _isPassSelectionVisible;

	private int _passTypeToSelectCount;

	private bool _isExtendedDescriptionVisible;

	private string _extendedDescription;

	private bool _passIsActivated;

	private bool _isPayBySbpVisible;

	private bool _isPayTypeSelectionVisible;

	private bool _isZoneInfoVisible;

	private string _inStopName;

	private string _outStopName;

	private PassForPaymentSearchResult _passForPaymentSearchResult;

	public bool IsMiniScannerActive
	{
		get
		{
			return _isMiniScannerActive;
		}
		private set
		{
			if (_isMiniScannerActive != value)
			{
				Diag.Write("Route", $"RouteVM#{Diag.Id(this):X} IsMiniScannerActive {_isMiniScannerActive} -> {value}");
			}
			SetProperty(ref _isMiniScannerActive, value, "IsMiniScannerActive");
		}
	}

	public bool IsRouteVisible
	{
		get
		{
			return _isRouteVisible;
		}
		private set
		{
			SetProperty(ref _isRouteVisible, value, "IsRouteVisible");
		}
	}

	public string RouteInfo
	{
		get
		{
			return _routeInfo;
		}
		private set
		{
			SetProperty(ref _routeInfo, value, "RouteInfo");
		}
	}

	public decimal Amount
	{
		get
		{
			return _amount;
		}
		private set
		{
			SetProperty(ref _amount, value, "Amount");
		}
	}

	public int PassLeftTrips
	{
		get
		{
			return _passLeftTrips;
		}
		private set
		{
			SetProperty(ref _passLeftTrips, value, "PassLeftTrips");
		}
	}

	public DateTimeOffset PassEndTime
	{
		get
		{
			return _passEndTime;
		}
		private set
		{
			SetProperty(ref _passEndTime, value, "PassEndTime");
		}
	}

	public bool PassIsByDate
	{
		get
		{
			return _passIsByDate;
		}
		private set
		{
			SetProperty(ref _passIsByDate, value, "PassIsByDate");
		}
	}

	public string PayText
	{
		get
		{
			return _payText;
		}
		private set
		{
			SetProperty(ref _payText, value, "PayText");
		}
	}

	public string PayWithPassText
	{
		get
		{
			return _payWithPassText;
		}
		private set
		{
			SetProperty(ref _payWithPassText, value, "PayWithPassText");
		}
	}

	public bool IsPayVisible
	{
		get
		{
			return _isPayVisible;
		}
		private set
		{
			SetProperty(ref _isPayVisible, value, "IsPayVisible");
		}
	}

	public bool IsPayWithPassVisible
	{
		get
		{
			return _isPayWithPassVisible;
		}
		private set
		{
			SetProperty(ref _isPayWithPassVisible, value, "IsPayWithPassVisible");
		}
	}

	public bool IsPassSelectionVisible
	{
		get
		{
			return _isPassSelectionVisible;
		}
		private set
		{
			SetProperty(ref _isPassSelectionVisible, value, "IsPassSelectionVisible");
		}
	}

	public int PassTypeToSelectCount
	{
		get
		{
			return _passTypeToSelectCount;
		}
		private set
		{
			SetProperty(ref _passTypeToSelectCount, value, "PassTypeToSelectCount");
		}
	}

	public bool IsExtendedDescriptionVisible
	{
		get
		{
			return _isExtendedDescriptionVisible;
		}
		private set
		{
			SetProperty(ref _isExtendedDescriptionVisible, value, "IsExtendedDescriptionVisible");
		}
	}

	public string ExtendedDescription
	{
		get
		{
			return _extendedDescription;
		}
		private set
		{
			SetProperty(ref _extendedDescription, value, "ExtendedDescription");
		}
	}

	public bool PassIsActivated
	{
		get
		{
			return _passIsActivated;
		}
		private set
		{
			SetProperty(ref _passIsActivated, value, "PassIsActivated");
		}
	}

	public bool IsPayBySbpVisible
	{
		get
		{
			return _isPayBySbpVisible;
		}
		private set
		{
			SetProperty(ref _isPayBySbpVisible, value, "IsPayBySbpVisible");
		}
	}

	public bool IsPayTypeSelectionVisible
	{
		get
		{
			return _isPayTypeSelectionVisible;
		}
		private set
		{
			SetProperty(ref _isPayTypeSelectionVisible, value, "IsPayTypeSelectionVisible");
		}
	}

	public bool IsZoneInfoVisible
	{
		get
		{
			return _isZoneInfoVisible;
		}
		private set
		{
			SetProperty(ref _isZoneInfoVisible, value, "IsZoneInfoVisible");
		}
	}

	public string InStopName
	{
		get
		{
			return _inStopName;
		}
		private set
		{
			SetProperty(ref _inStopName, value, "InStopName");
		}
	}

	public string OutStopName
	{
		get
		{
			return _outStopName;
		}
		private set
		{
			SetProperty(ref _outStopName, value, "OutStopName");
		}
	}

	public ICommand CancelCmd => new DelegateCommandAsync(Cancel);

	public ICommand SelectRouteManuallyCmd => new DelegateCommandAsync(SelectRouteManually);

	public ICommand SelectRouteByQrCodeCmd => new DelegateCommandAsync(SelectRouteByQrCode);

	public ICommand MiniQrCodeScannedCmd => new DelegateCommandAsync<string>(OnMiniQrCodeScanned);

	public ICommand PayCmd => new DelegateCommandAsync(PayOrSelectRoute);

	public ICommand ShowActivePassSelectionCmd => new DelegateCommandAsync(ShowActivePassSelection);

	public ICommand ShowPayTypeSelectionCmd => new DelegateCommandAsync(ShowPayTypeSelection);

	public event Func<Task> RouteStateChanged;

	public event Func<Task> ParentUpdateBalanceAndLastTicketRequested;

	public MainRouteVM(CommonServices commonServices, MainPayInteractor payInteractor, MainSelectRouteManuallyInteractor selectRouteManuallyInteractor, MainSelectRouteByQrCodeInteractor selectRouteByQrCodeInteractor, MainSelectSubRouteInteractor selectSubRouteInteractor, MainPayTypeSelectionVisibility payTypeSelectionVisibility, AutoUsePassInteractor autoUsePassInteractor, AutoBuyFlowCoordinator autoBuyFlow, IMainBuyPassInteractor buyPassInteractor, IUserDataStorage userData, IDevice device)
		: base(commonServices)
	{
		_payInteractor = payInteractor;
		_payInteractor.ResetRouteAndUpdateRequested += ResetRouteAndUpdate;
		_selectRouteManuallyInteractor = selectRouteManuallyInteractor;
		_selectRouteManuallyInteractor.ShowNoTariffsErrorRequested += ShowNoTariffsError;
		_selectRouteByQrCodeInteractor = selectRouteByQrCodeInteractor;
		_selectRouteByQrCodeInteractor.ShowNoTariffsErrorRequested += ShowNoTariffsError;
		_selectRouteByQrCodeInteractor.SetRouteStateRequested += SetRouteState;
		_selectRouteByQrCodeInteractor.ValidQrDetectedForMiniScanner += StopMiniScanner;
		_selectRouteByQrCodeInteractor.MiniScannerResumeIfNoRouteRequested += StartMiniScannerIfReadyAsync;
		_selectRouteByQrCodeInteractor.PrepareAutoUseRequested += PrepareAutoUseAfterQr;
		_selectRouteByQrCodeInteractor.MiniScannerErrorNotice += ShowMiniScannerNotice;
		_selectRouteByQrCodeInteractor.MiniScannerClearNotice += ClearMiniScannerNotice;
		_selectSubRouteInteractor = selectSubRouteInteractor;
		_payTypeSelectionVisibility = payTypeSelectionVisibility;
		_autoUsePassInteractor = autoUsePassInteractor;
		_autoBuyFlow = autoBuyFlow;
		_buyPassInteractor = buyPassInteractor;
		_userData = userData;
		_device = device;
	}

	private void PrepareAutoUseAfterQr()
	{
		_pendingAutoUseAfterQr = true;
	}

	public void SetPageActive(bool active)
	{
		Diag.Write("Route", $"RouteVM#{Diag.Id(this):X} SetPageActive({active}) scannerActive={IsMiniScannerActive} routeSelected={IsRouteSelected()} busy={IsBusy}");
		_isPageActive = active;
		if (!active)
		{
			StopMiniScanner();
			ClearMiniScannerNotice();
		}
	}

	private static string Callers()
	{
		try
		{
			string[] lines = Environment.StackTrace.Split('\n');
			return string.Join(" <- ", lines.Skip(3).Take(4).Select((string l) => l.Trim().Replace("at TransportMobileClient.", "")));
		}
		catch
		{
			return "?";
		}
	}

	public void StopMiniScanner()
	{
		if (IsMiniScannerActive)
		{
			if (Diag.Enabled)
			{
				Diag.Write("Route", $"RouteVM#{Diag.Id(this):X} StopMiniScanner via {Callers()}");
			}
			IsMiniScannerActive = false;
		}
	}

	private bool _isStartingMiniScanner;

	private bool _cameraPermissionGranted;

	private string _miniScannerNoticeText;

	private bool _isMiniScannerNoticeVisible;

	private System.Threading.CancellationTokenSource _noticeCts;

	public event Action MiniScannerDisposeRequested;

	public string MiniScannerNoticeText
	{
		get
		{
			return _miniScannerNoticeText;
		}
		private set
		{
			SetProperty(ref _miniScannerNoticeText, value, "MiniScannerNoticeText");
		}
	}

	public bool IsMiniScannerNoticeVisible
	{
		get
		{
			return _isMiniScannerNoticeVisible;
		}
		private set
		{
			SetProperty(ref _isMiniScannerNoticeVisible, value, "IsMiniScannerNoticeVisible");
		}
	}

	public void RequestDisposeMiniScanner()
	{
		Diag.Write("Route", $"RouteVM#{Diag.Id(this):X} RequestDisposeMiniScanner");
		ClearMiniScannerNotice();
		MiniScannerDisposeRequested?.Invoke();
	}

	public void ShowMiniScannerNotice(string text)
	{
		if (string.IsNullOrWhiteSpace(text))
		{
			return;
		}
		try { _noticeCts?.Cancel(); } catch { }
		System.Threading.CancellationTokenSource cts = new System.Threading.CancellationTokenSource();
		_noticeCts = cts;
		MiniScannerNoticeText = text;
		IsMiniScannerNoticeVisible = true;
		_ = Task.Run(async () =>
		{
			try
			{
				await Task.Delay(5000, cts.Token);
				if (!cts.IsCancellationRequested && _noticeCts == cts)
				{
					ClearMiniScannerNotice();
				}
			}
			catch (OperationCanceledException)
			{
			}
			catch (Exception exception)
			{
				Log.Error(exception, "Mini scanner notice timer failed");
			}
		});
	}

	public void ClearMiniScannerNotice()
	{
		try { _noticeCts?.Cancel(); } catch { }
		_noticeCts = null;
		if (IsMiniScannerNoticeVisible)
		{
			IsMiniScannerNoticeVisible = false;
		}
	}

	public async Task StartMiniScannerIfReadyAsync()
	{
		if (Diag.Enabled)
		{
			Diag.Write("Route", $"RouteVM#{Diag.Id(this):X} StartMiniScanner: android={_device.IsAndroidPlatform} pageActive={_isPageActive} routeSelected={IsRouteSelected()} busy={IsBusy} active={IsMiniScannerActive} starting={_isStartingMiniScanner} permGranted={_cameraPermissionGranted} via {Callers()}");
		}
		if (!_device.IsAndroidPlatform || !_isPageActive || IsRouteSelected() || IsBusy)
		{
			Diag.Write("Route", $"RouteVM#{Diag.Id(this):X} StartMiniScanner: guard failed -> StopMiniScanner");
			StopMiniScanner();
			return;
		}
		if (IsMiniScannerActive || _isStartingMiniScanner)
		{
			Diag.Write("Route", $"RouteVM#{Diag.Id(this):X} StartMiniScanner: early return (already active={IsMiniScannerActive} starting={_isStartingMiniScanner})");
			return;
		}
		_isStartingMiniScanner = true;
		try
		{
			PermissionStatus status = PermissionStatus.Granted;
			if (!_cameraPermissionGranted)
			{
				status = await Permissions.CheckStatusAsync<Permissions.Camera>();
				if (status != PermissionStatus.Granted && !_cameraPermissionRequested)
				{
					_cameraPermissionRequested = true;
					status = await Permissions.RequestAsync<Permissions.Camera>();
				}
				_cameraPermissionGranted = status == PermissionStatus.Granted;
			}
			if (status == PermissionStatus.Granted && _isPageActive && !IsRouteSelected() && !IsBusy)
			{
				Diag.Write("Route", $"RouteVM#{Diag.Id(this):X} StartMiniScanner: setting IsMiniScannerActive=true");
				IsMiniScannerActive = true;
			}
			else
			{
				Diag.Write("Route", $"RouteVM#{Diag.Id(this):X} StartMiniScanner REJECTED: permission={status} pageActive={_isPageActive} routeSelected={IsRouteSelected()} busy={IsBusy}");
				StopMiniScanner();
			}
		}
		catch (Exception exception)
		{
			Log.Error(exception, "Failed to start mini QR scanner");
			Diag.WriteNativeException("Route", "StartMiniScanner exception", exception);
			StopMiniScanner();
		}
		finally
		{
			_isStartingMiniScanner = false;
		}
	}

	private async Task OnMiniQrCodeScanned(string rawQr)
	{
		try
		{
			Diag.Write("Route", "Mini QR scanned, length=" + (rawQr?.Length ?? -1));
			if (!MainThread.IsMainThread)
			{
				MainThread.BeginInvokeOnMainThread(async () =>
				{
					try
					{
						await _selectRouteByQrCodeInteractor.RunFromMiniScanner(rawQr);
					}
					catch (Exception ex)
					{
						Log.Error(ex, "Mini QR scan handling failed (main thread)");
					}
				});
				return;
			}
			await _selectRouteByQrCodeInteractor.RunFromMiniScanner(rawQr);
		}
		catch (Exception exception)
		{
			Log.Error(exception, "Mini QR scan handling failed");
		}
	}

	private async Task SelectRouteManually()
	{
		StopMiniScanner();
		ClearMiniScannerNotice();
		_autoBuyFlow.Clear();
		await _selectRouteManuallyInteractor.Run();
	}

	public void SetParentBusyVM(BusyVM busy)
	{
		Busy = busy;
		_payInteractor.SetBusyVM(busy);
		_selectRouteManuallyInteractor.SetBusyVM(busy);
		_selectRouteByQrCodeInteractor.SetBusyVM(busy);
		_selectSubRouteInteractor.SetBusyVM(busy);
		_buyPassInteractor.SetBusyVM(busy);
	}

	public async Task SetRouteState(RouteState state)
	{
		State.MainVM.RouteState = state;
		if (IsRouteSelected())
		{
			StopMiniScanner();
		}
		await RouteStateChanged();
		Log.Debug("After RouteStateChanged: SelectSubRouteIfNeeded()");
		bool subRoutePending = await SelectSubRouteIfNeeded(state);
		bool zonePending = false;
		if (!subRoutePending)
		{
			Log.Debug("After RouteStateChanged: SelectStationsIfNeeded()");
			zonePending = await SelectZoneIfNeeded();
		}
		if (IsRouteSelected() && !subRoutePending && !zonePending && _pendingAutoUseAfterQr)
		{
			_pendingAutoUseAfterQr = false;
			await ExecutePendingAutoUseAsync();
		}
		else if (!IsRouteSelected())
		{
			await StartMiniScannerIfReadyAsync();
		}
	}

	private async Task ExecutePendingAutoUseAsync()
	{
		try
		{
			string phone = await _userData.GetVerifiedPhoneNumber();
			decimal balance = string.IsNullOrEmpty(phone) ? 0m : await _userData.GetWalletBalance(phone);
			decimal ridePrice = State.MainVM.RouteZone?.Price ?? State.MainVM.Route.Price;

			// Pass 1: already available options (owned passes, account payment only if balance is enough)
			AutoUseActionResult action = await _autoUsePassInteractor.DetermineActionAsync(State.MainVM.Route, State.MainVM.RouteQr, balance, ridePrice);
			if (action.ActionType == AutoUseActionType.PayWithPass && action.Pass != null)
			{
				_autoBuyFlow.Clear();
				await SelectSubRouteIfNeededOrPay(action.Pass);
				return;
			}
			if (action.ActionType == AutoUseActionType.PayFromAccount)
			{
				_autoBuyFlow.Clear();
				await Pay(null);
				return;
			}

			// Pass 2: buy a pass (with SBP top-up if required)
			Route route = State.MainVM.Route;
			Pass passToBuy = await _autoBuyFlow.FindPassToAutoBuyAsync(route);
			if (passToBuy != null)
			{
				bool started = await _autoBuyFlow.StartAutoBuyForRouteAsync(State.MainVM.RouteState, passToBuy, balance, BuyPassForRouteAsync);
				if (started)
				{
					return;
				}
				if (!string.IsNullOrEmpty(_autoBuyFlow.LastNotice))
				{
					ShowMiniScannerNotice(_autoBuyFlow.LastNotice);
					return;
				}
			}

			// Fallback: single ride from account (SBP redirect) if enabled
			if (await _autoUsePassInteractor.IsAccountPaymentEnabledAsync())
			{
				_autoBuyFlow.Clear();
				await Pay(null);
			}
		}
		catch (Exception exception)
		{
			Log.Error(exception, "AutoUse/AutoBuy execution failed");
		}
	}

	public Task BuyPassForRouteAsync(RouteState routeState, Pass pass)
	{
		DateTimeOffset? expectedStart = (pass != null && pass.IsByDate && !pass.IsDelayedActivation) ? DateTimeOffset.Now : null;
		return _buyPassInteractor.Run(routeState, pass, TicketVmActionOnConfirmation.Back, expectedStart, 0);
	}

	public async Task PayWithCachedRouteAndPassAsync(RouteState routeState, ActivePass pass)
	{
		if (routeState?.Route == null || pass == null)
		{
			return;
		}
		State.MainVM.RouteState = routeState;
		await SelectSubRouteIfNeededOrPay(pass);
	}

	public async Task<bool> SelectSubRouteIfNeeded()
	{
		RouteState routeState = State.MainVM.RouteState;
		return await SelectSubRouteIfNeeded(routeState);
	}

	private async Task<bool> SelectSubRouteIfNeeded(RouteState state)
	{
		if (!IsRouteSelected())
		{
			Log.Debug("Выбор подмаршрута не требуется: маршрут не выбран");
			return false;
		}
		if (state.Route.IsSubRoute)
		{
			Log.Debug("Выбор подмаршрута не требуется: подмаршрут уже выбран");
			return false;
		}
		if (IsPayTypeSelectionVisible)
		{
			Log.Debug("Выбор подмаршрута не требуется: доступен выбор способа оплаты");
			return false;
		}
		MainSelectSubRouteInteractor selectSubRouteInteractor = _selectSubRouteInteractor;
		Route route = state.Route;
		string vehicleId = state.RouteQr.VehicleId;
		bool isPassSelectionVisible = IsPassSelectionVisible;
		PassForPaymentSearchResult passForPaymentSearchResult = _passForPaymentSearchResult;
		MainSelectSubRouteInteractor.AfterRouteSelectionOrPassBuyingResult afterRouteSelectionOrPassBuyingResult = await selectSubRouteInteractor.AfterRouteSelectionOrPassBuying(route, vehicleId, isPassSelectionVisible, (object)passForPaymentSearchResult != null && passForPaymentSearchResult.PassForPayment?.Pass?.SubTripRequire == true);
		if (afterRouteSelectionOrPassBuyingResult.ServerSubRoute != null)
		{
			await OnSubRouteSelected(SubRouteManualSelectionType.NoPassSelection, _passForPaymentSearchResult?.PassForPayment?.ActivePass, afterRouteSelectionOrPassBuyingResult.ServerSubRoute);
			return false;
		}
		return afterRouteSelectionOrPassBuyingResult.WithSubRouteSelection;
	}

	public async Task SelectSubRouteIfNeededOrPay(ActivePass selectedPass)
	{
		MainSelectSubRouteInteractor.AfterActivePassSelectionResult afterActivePassSelectionResult = await _selectSubRouteInteractor.AfterActivePassSelection(State.MainVM.Route, State.MainVM.RouteQr.VehicleId, selectedPass);
		if (!afterActivePassSelectionResult.WithSubRouteSelection)
		{
			await Pay(selectedPass);
		}
		else if (afterActivePassSelectionResult.ServerSubRoute != null)
		{
			await OnSubRouteSelected(SubRouteManualSelectionType.WithPassSelection, selectedPass, afterActivePassSelectionResult.ServerSubRoute);
		}
	}

	public async Task OnSubRouteSelected(SubRouteManualSelectionType selectionType, ActivePass selectedPass, Route selectedSubRoute)
	{
		switch (selectionType)
		{
		case SubRouteManualSelectionType.NoPassSelection:
		{
			RouteQr routeQr2 = State.MainVM.RouteQr with
			{
				RouteId = selectedSubRoute.RouteId
			};
			await SetRouteState(new RouteState(selectedSubRoute, routeQr2, State.MainVM.RouteZone));
			await SelectZoneIfNeeded();
			break;
		}
		case SubRouteManualSelectionType.WithPassSelection:
		{
			RouteQr routeQr = State.MainVM.RouteQr with
			{
				RouteId = selectedSubRoute.RouteId
			};
			await SetRouteState(new RouteState(selectedSubRoute, routeQr, State.MainVM.RouteZone));
			await Pay(selectedPass);
			break;
		}
		default:
			Log.Error($"Not supported sub route selection type: {selectionType}");
			break;
		}
	}

	private async Task<bool> SelectZoneIfNeeded()
	{
		if (!IsRouteSelected())
		{
			return false;
		}
		if (State.MainVM.Route.HasZones && State.MainVM.RouteZone == null)
		{
			Log.Debug("Показываем выбор остановки входа");
			await Navigation.ShowInStopSelection();
			return true;
		}
		Log.Debug($"Не показываем выбор остановки входа: RouteId={State.MainVM.Route.RouteId} RouteHasZones={State.MainVM.Route.HasZones} RouteZone={State.MainVM.RouteZone}");
		return false;
	}

	public async Task OnZoneSelected(RouteZone zone)
	{
		await SetRouteState(State.MainVM.RouteState with
		{
			Zone = zone
		});
	}

	public bool IsRouteSelected()
	{
		return State.MainVM.Route != null;
	}

	public void SetPassForPayment(PassForPaymentSearchResult passForPaymentSearchResult)
	{
		_passForPaymentSearchResult = passForPaymentSearchResult;
	}

	public async Task Update(bool isLastPaymentTicketVisible, Ticket lastPaymentTicket, PassForPaymentSearchResult passForPaymentSearchResult)
	{
		IsRouteVisible = IsRouteSelected();
		if (!IsRouteVisible)
		{
			return;
		}
		Route route = State.MainVM.Route;
		RouteInfo = route.Name;
		IsZoneInfoVisible = State.MainVM.RouteZone != null;
		if (IsZoneInfoVisible)
		{
			Amount = State.MainVM.RouteZone.Price;
			InStopName = State.MainVM.RouteZone.InStop.Name;
			OutStopName = State.MainVM.RouteZone.OutStop.Name;
		}
		else
		{
			Amount = route.Price;
		}
		PassForPayment passForPayment = passForPaymentSearchResult?.PassForPayment;
		bool hasOneActivePass = passForPayment?.ActivePass != null;
		bool isSameRouteAsBefore = MainRouteVMExtensions.IsSameRouteAsBefore(isLastPaymentTicketVisible, hasOneActivePass, lastPaymentTicket, passForPayment, route.RouteId);
		IsPayTypeSelectionVisible = await _payTypeSelectionVisibility.Invoke(passForPayment, State.MainVM.RouteQr.VehicleId);
		IsPassSelectionVisible = (object)passForPaymentSearchResult != null && passForPaymentSearchResult.PassTypeToSelectCount > 0;
		IsPayVisible = !hasOneActivePass && !IsPassSelectionVisible;
		IsPayWithPassVisible = hasOneActivePass && !IsPayTypeSelectionVisible;
		PayText = (isSameRouteAsBefore ? "Оплатить ещё раз" : "Оплатить проезд");
		if (hasOneActivePass)
		{
			PayWithPassText = (isSameRouteAsBefore ? "Проездной ещё раз" : "Использовать проездной");
			PassLeftTrips = (passForPayment?.ActivePass?.RemainingTravelCount).GetValueOrDefault();
			PassEndTime = passForPayment?.ActivePass?.EndDateTime?.ToLocalTime() ?? DateTimeOffset.Now;
			PassIsByDate = passForPayment?.Pass?.IsByDate == true;
			if ((object)passForPayment != null && passForPayment.Pass?.IsDelayedActivation == true)
			{
				bool flag = passForPayment.ActivePass?.EndDateTime.HasValue ?? false;
				IsExtendedDescriptionVisible = !flag;
				ExtendedDescription = passForPayment.Pass?.ExtendedDescription;
				PassIsActivated = flag;
			}
		}
		else if (IsPassSelectionVisible)
		{
			PassTypeToSelectCount = passForPaymentSearchResult?.PassTypeToSelectCount ?? 0;
		}
	}

	public void Update(bool canBuyTicket)
	{
		_canBuyTicket = canBuyTicket;
		IsPayBySbpVisible = IsRouteVisible && IsPayVisible && (!canBuyTicket || State.MainVM.Route.PayBySbp);
	}

	public async Task Cancel()
	{
		_pendingAutoUseAfterQr = false;
		_autoBuyFlow.Clear();
		ClearMiniScannerNotice();
		await SetRouteState(new RouteState(null, null, null));
	}

	private async Task PayOrSelectRoute()
	{
		if (!IsRouteSelected())
		{
			await SelectRouteByQrCode();
		}
		else
		{
			await Pay(_passForPaymentSearchResult?.PassForPayment?.ActivePass);
		}
	}

	private async Task SelectRouteByQrCode()
	{
		StopMiniScanner();
		await Task.Delay(60);
		await _selectRouteByQrCodeInteractor.Run();
	}

	public Task Pay(ActivePass pass)
	{
		return _payInteractor.Run(new PayParams(State.MainVM.RouteState, pass));
	}

	private async Task ShowActivePassSelection()
	{
		if (!IsBusy)
		{
			await Navigation.ShowActivePassSelection();
		}
	}

	private async Task ShowPayTypeSelection()
	{
		if (!IsBusy)
		{
			await Navigation.ShowPayTypeSelection(_canBuyTicket);
		}
	}

	private async Task ResetRouteAndUpdate()
	{
		await ParentUpdateBalanceAndLastTicketRequested();
		await Cancel();
	}

	private Task ShowNoTariffsError()
	{
		return Dialogs.ShowNoTariffsError(Log);
	}
}
