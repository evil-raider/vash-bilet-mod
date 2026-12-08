using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using NLog;
using Prism.Navigation;
using TransportMobileClient.Events;
using TransportMobileClient.Storage;
using TransportMobileClient.Utils;
using Xamarin.Forms;

namespace TransportMobileClient.ViewModels;

public class TicketVM : ViewModelBase, IInitializeAsync, IDestructible
{
	private static readonly ILogger Log = Logs.Get<TicketVM>();

	private readonly SqliteRepository _rep;

	private readonly ITasking _tasking;

	private readonly IMyTimer _callUpdateForAllowingCancelTimer;

	private readonly OpenSbpUrl _openSbpUrl;

	private TicketVmData _data;

	private bool _wasSbpUrlOpened;

	private SubscriptionList _subscriptions;

	private const int TicketDirectPaymentStartedSubscriptionIndex = 2;

	private bool _isPassForBuying;

	private string _passForBuyingDescription;

	private string _passForBuyingRoutes;

	private bool _isTicketProcessing;

	private string _ticketProcessingText;

	private string _ticketProcessedText;

	private string _ticketCanceledText;

	private bool _isThankYouVisible;

	private string _cancelProgressText;

	private TicketStates _ticketState;

	private bool _isDynamicCodeVisible;

	private string _orgName;

	private string _orderNumber;

	private string _serialNumber;

	private DateTimeOffset _dateStart;

	private string _routeName;

	private bool _isZoneInfoVisible;

	private string _startBusStop;

	private string _endBusStop;

	private string _vehicleId;

	private decimal _price;

	private string _dynamicCode;

	private bool _isDynamicCodeBold;

	private Color _dynamicCodeColor;

	private bool _canShowQrCode;

	private bool _canShowCheck;

	private bool _canCancel;

	private bool _isAmountVisible;

	private Ticket Ticket => _data.Ticket;

	public bool IsPassForBuying
	{
		get
		{
			return _isPassForBuying;
		}
		private set
		{
			SetProperty(ref _isPassForBuying, value, "IsPassForBuying");
		}
	}

	public string PassForBuyingDescription
	{
		get
		{
			return _passForBuyingDescription;
		}
		private set
		{
			SetProperty(ref _passForBuyingDescription, value, "PassForBuyingDescription");
		}
	}

	public string PassForBuyingRoutes
	{
		get
		{
			return _passForBuyingRoutes;
		}
		private set
		{
			SetProperty(ref _passForBuyingRoutes, value, "PassForBuyingRoutes");
		}
	}

	public bool IsTicketProcessing
	{
		get
		{
			return _isTicketProcessing;
		}
		private set
		{
			SetProperty(ref _isTicketProcessing, value, "IsTicketProcessing");
		}
	}

	public string TicketProcessingText
	{
		get
		{
			return _ticketProcessingText;
		}
		private set
		{
			SetProperty(ref _ticketProcessingText, value, "TicketProcessingText");
		}
	}

	public string TicketProcessedText
	{
		get
		{
			return _ticketProcessedText;
		}
		private set
		{
			SetProperty(ref _ticketProcessedText, value, "TicketProcessedText");
		}
	}

	public string TicketCanceledText
	{
		get
		{
			return _ticketCanceledText;
		}
		private set
		{
			SetProperty(ref _ticketCanceledText, value, "TicketCanceledText");
		}
	}

	public bool IsThankYouVisible
	{
		get
		{
			return _isThankYouVisible;
		}
		private set
		{
			SetProperty(ref _isThankYouVisible, value, "IsThankYouVisible");
		}
	}

	public string CancelProgressText
	{
		get
		{
			return _cancelProgressText;
		}
		private set
		{
			SetProperty(ref _cancelProgressText, value, "CancelProgressText");
		}
	}

	public TicketStates TicketState
	{
		get
		{
			return _ticketState;
		}
		private set
		{
			SetProperty(ref _ticketState, value, "TicketState");
		}
	}

	public bool IsDynamicCodeVisible
	{
		get
		{
			return _isDynamicCodeVisible;
		}
		private set
		{
			SetProperty(ref _isDynamicCodeVisible, value, "IsDynamicCodeVisible");
		}
	}

	public string OrgName
	{
		get
		{
			return _orgName;
		}
		private set
		{
			SetProperty(ref _orgName, value, "OrgName");
		}
	}

	public string OrderNumber
	{
		get
		{
			return _orderNumber;
		}
		private set
		{
			SetProperty(ref _orderNumber, value, "OrderNumber");
		}
	}

	public string SerialNumber
	{
		get
		{
			return _serialNumber;
		}
		private set
		{
			SetProperty(ref _serialNumber, value, "SerialNumber");
		}
	}

	public DateTimeOffset DateStart
	{
		get
		{
			return _dateStart;
		}
		private set
		{
			SetProperty(ref _dateStart, value, "DateStart");
		}
	}

	public string RouteName
	{
		get
		{
			return _routeName;
		}
		private set
		{
			SetProperty(ref _routeName, value, "RouteName");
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

	public string StartBusStop
	{
		get
		{
			return _startBusStop;
		}
		private set
		{
			SetProperty(ref _startBusStop, value, "StartBusStop");
		}
	}

	public string EndBusStop
	{
		get
		{
			return _endBusStop;
		}
		private set
		{
			SetProperty(ref _endBusStop, value, "EndBusStop");
		}
	}

	public string VehicleId
	{
		get
		{
			return _vehicleId;
		}
		private set
		{
			SetProperty(ref _vehicleId, value, "VehicleId");
		}
	}

	public decimal Price
	{
		get
		{
			return _price;
		}
		private set
		{
			SetProperty(ref _price, value, "Price");
		}
	}

	public string DynamicCode
	{
		get
		{
			return _dynamicCode;
		}
		private set
		{
			SetProperty(ref _dynamicCode, value, "DynamicCode");
		}
	}

	public bool IsDynamicCodeBold
	{
		get
		{
			return _isDynamicCodeBold;
		}
		private set
		{
			SetProperty(ref _isDynamicCodeBold, value, "IsDynamicCodeBold");
		}
	}

	public Color DynamicCodeColor
	{
		get
		{
			return _dynamicCodeColor;
		}
		private set
		{
			SetProperty(ref _dynamicCodeColor, value, "DynamicCodeColor");
		}
	}

	public bool CanShowQrCode
	{
		get
		{
			return _canShowQrCode;
		}
		private set
		{
			SetProperty(ref _canShowQrCode, value, "CanShowQrCode");
		}
	}

	public bool CanShowCheck
	{
		get
		{
			return _canShowCheck;
		}
		private set
		{
			SetProperty(ref _canShowCheck, value, "CanShowCheck");
		}
	}

	public bool CanCancel
	{
		get
		{
			return _canCancel;
		}
		private set
		{
			SetProperty(ref _canCancel, value, "CanCancel");
		}
	}

	public bool IsAmountVisible
	{
		get
		{
			return _isAmountVisible;
		}
		private set
		{
			SetProperty(ref _isAmountVisible, value, "IsAmountVisible");
		}
	}

	public ICommand ShowQrCodeCmd => new DelegateCommandAsync(ShowQrCode).ObservesCanExecute(() => CanShowQrCode);

	public ICommand ShowCheckCmd => new DelegateCommandAsync(ShowCheck).ObservesCanExecute(() => CanShowCheck);

	public ICommand CancelCmd => new DelegateCommandAsync(Cancel).ObservesCanExecute(() => CanCancel);

	public event Action TicketConfirmed = () =>
	{
	};

	public TicketVM(CommonServices commonServices, SqliteRepository rep, ITasking tasking, IMyTimerFactory timerFactory, OpenSbpUrl openSbpUrl)
		: base(commonServices)
	{
		_rep = rep;
		_tasking = tasking;
		_openSbpUrl = openSbpUrl;
		_callUpdateForAllowingCancelTimer = timerFactory.InUi(Update);
	}

	public async Task InitializeAsync(INavigationParameters ps)
	{
		_ = 1;
		try
		{
			Log.Debug("InitializeAsync() started");
			InitFromNavigationParams(ps);
			InitIndependentFromPass();
			await InitDependentFromPass();
			Update();
			await InitIfTicketIsProcessing();
			Log.Debug("InitializeAsync() finished");
		}
		catch (Exception exception)
		{
			Log.Error(exception, "Не удалось выполнить инициализацию экрана билета");
		}
	}

	private void InitFromNavigationParams(INavigationParameters ps)
	{
		_data = ps.GetValue<TicketVmData>("Data");
	}

	private void InitIndependentFromPass()
	{
		OrgName = Ticket.OrganizationName;
		OrderNumber = Ticket.OrderNumber.ToString().PadLeft(6, '0');
		SerialNumber = Ticket.GetMaskedSerialNumber();
		DateStart = Ticket.DateStart.ToLocalTime();
		RouteName = Ticket.RouteName;
		StartBusStop = Ticket.StartBusStop ?? string.Empty;
		EndBusStop = Ticket.EndBusStop ?? string.Empty;
		VehicleId = Ticket.VehicleId;
		Price = Ticket.Price;
		DynamicCode = string.Empty;
	}

	private async Task InitDependentFromPass()
	{
		IsPassForBuying = Ticket.IsPassForBuying;
		IsZoneInfoVisible = !IsPassForBuying && Ticket.StartBusStop.IsNotNullNorEmpty();
		TicketProcessingText = (IsPassForBuying ? "Проездной оформляется" : "Билет оформляется");
		TicketProcessedText = (IsPassForBuying ? "Проездной" : ("Билет № " + OrderNumber));
		TicketCanceledText = (IsPassForBuying ? "Проездной отменён" : "Билет отменён");
		CancelProgressText = (IsPassForBuying ? "Отмена проездного..." : "Отмена билета...");
		if (!IsPassForBuying)
		{
			return;
		}
		int passId = Ticket.PassId.GetValueOrThrow();
		Pass pass = await _rep.Passes.ById(passId);
		List<Route> source = await _rep.Passes.AllowedRoutes(passId);
		if (pass == null)
		{
			Log.Error($"Проездной для покупки не найден в БД: Id={passId}");
			PassForBuyingDescription = null;
			PassForBuyingRoutes = null;
		}
		else
		{
			PassForBuyingDescription = pass.Description + " - " + pass.Price.Formatted() + " ₽";
			PassForBuyingRoutes = string.Join(", ", source.Select((Route x) => $"№{x.Number}{x.Letter}"));
		}
	}

	private async Task InitIfTicketIsProcessing()
	{
		if (Ticket.IsProcessing)
		{
			_subscriptions = SubscriptionList.New(Events.SubscribeUI<TicketConfirmedEvent>(OnTicketConfirmed), Events.SubscribeUI<TicketCancelledEvent>(OnTicketCancelled), Events.SubscribeUI<TicketDirectPaymentStarted>(OnTicketDirectPaymentStarted));
			await UpdateTicketAsync();
			await NavigateToSbpReplenishmentIfNeeded();
		}
	}

	public void Destroy()
	{
		UnsubscribeAllEvents();
		_callUpdateForAllowingCancelTimer.Dispose();
	}

	private async void OnTicketConfirmed(TicketConfirmedEvent ev)
	{
		_ = 3;
		try
		{
			IsBusy = true;
			if (ev.TicketId == Ticket.Id)
			{
				Log.Debug($"Ticket is confirmed: Id={ev.TicketId} OrderNumber={Ticket.OrderNumber}");
				UnsubscribeAllEvents();
				await UpdateTicketAsync();
				TicketConfirmed();
				await _tasking.Delay(TimeSpan.FromSeconds(1.0), default);
				if (_data.Action == TicketVmActionOnConfirmation.Back)
				{
					await Navigation.GoBackAsync();
				}
				else if (_data.Action == TicketVmActionOnConfirmation.ActivePasses)
				{
					await Navigation.ShowActivePasses(fromMenu: false);
				}
			}
		}
		catch (Exception exception)
		{
			Log.Error(exception, "Ошибка обработки события подтверждения билета");
		}
		finally
		{
			IsBusy = false;
		}
	}

	private async void OnTicketCancelled(TicketCancelledEvent ev)
	{
		try
		{
			if (ev.TicketId == Ticket.Id)
			{
				Log.Debug($"Ticket is cancelled: Id={ev.TicketId} OrderNumber={Ticket.OrderNumber}");
				UnsubscribeAllEvents();
				await UpdateTicketAsync();
			}
		}
		catch (Exception exception)
		{
			Log.Error(exception, "Ошибка обработки события отмены билета");
		}
	}

	private async void OnTicketDirectPaymentStarted(TicketDirectPaymentStarted ev)
	{
		if (ev.TicketId != Ticket.Id)
		{
			return;
		}
		try
		{
			Log.Debug($"OnTicketDirectPaymentStarted(): TicketId={ev.TicketId}");
			await UpdateTicketAsync();
			await NavigateToSbpReplenishmentIfNeeded();
		}
		catch (Exception exception)
		{
			Log.Error(exception, "Ошибка обработки события начала прямой оплаты");
		}
	}

	private async Task UpdateTicketAsync()
	{
		Ticket ticket = await _rep.Tickets.ById(Ticket.Id);
		if (ticket != null)
		{
			_data = _data with
			{
				Ticket = ticket
			};
			Update();
		}
	}

	private void Update()
	{
		DateTimeOffset dateTimeOffset = DeviceTime.Now();
		TicketState = Ticket.GetTicketState(dateTimeOffset);
		IsThankYouVisible = TicketState == TicketStates.Confirmed && !IsPassForBuying;
		_callUpdateForAllowingCancelTimer.Stop();
		bool flag = dateTimeOffset < DateStart.AddHours(1.0);
		IsTicketProcessing = Ticket.IsProcessing;
		IsDynamicCodeVisible = (!IsTicketProcessing & flag) && !IsPassForBuying;
		if (IsDynamicCodeVisible)
		{
			DynamicCode = GetDynamicCodeSymbol(Ticket.PictureId).symbol;
			IsDynamicCodeBold = GetDynamicCodeSymbol(Ticket.PictureId).isBold;
			DynamicCodeColor = GetDynamicCodeColor(Ticket.PictureColorId);
		}
		if (Ticket.IsCancelled)
		{
			IsDynamicCodeVisible = false;
		}
		IsAmountVisible = Ticket.IsShort || Ticket.IsPassForBuying;
		CanShowQrCode = !IsTicketProcessing && !Ticket.IsCancelled && !Ticket.IsPassForBuying;
		CanShowCheck = !IsTicketProcessing && !Ticket.IsCancelled && Ticket.CheckUrl != null && !Ticket.IsPassForPayment;
		if (IsTicketProcessing && !Ticket.IsCancellationRequested)
		{
			if (dateTimeOffset >= Ticket.DateStart.AddSeconds(30.0))
			{
				CanCancel = true;
			}
			else
			{
				CanCancel = false;
				TimeSpan after = Ticket.DateStart.AddSeconds(30.0) - dateTimeOffset + TimeSpan.FromSeconds(1.0);
				_callUpdateForAllowingCancelTimer.ExecuteAfter(after);
			}
		}
		else
		{
			CanCancel = false;
		}
		Log.Debug("Ticket updated: " + $"TicketState={TicketState} " + $"IsDynamicCodeVisible={IsDynamicCodeVisible} " + $"IsRecent={flag} " + $"Now={dateTimeOffset:dd.MM.yyyy HH:mm} " + $"DateStart={DateStart} " + "ServerId=" + Ticket.ServerId);
	}

	private async Task NavigateToSbpReplenishmentIfNeeded()
	{
		if (Ticket.IsDirectPayment && Ticket.IsProcessing && Ticket.GateUrl != null && !_wasSbpUrlOpened)
		{
			_wasSbpUrlOpened = true;
			Log.Debug("Получена ссылка '" + Ticket.GateUrl + "' для пополнения баланса через СБП");
			_subscriptions?.RemoveAt(2);
			await _openSbpUrl.Invoke(Ticket.GateUrl);
		}
	}

	public static (string symbol, bool isBold) GetDynamicCodeSymbol(string value)
	{
		return TicketSymbolNameToRepresentationMap.GetOrDefault(value, ("\uf111", false));
	}

	public static Color GetDynamicCodeColor(string colorName)
	{
		return TicketSymbolNameToColorMap.GetOrDefault(colorName, Color.FromHex("0000FF"));
	}

	private void UnsubscribeAllEvents()
	{
		_subscriptions?.RemoveAll();
		_subscriptions = null;
	}

	private Task ShowQrCode()
	{
		return Busy.Run(() => Navigation.ShowTicketQrCode(Ticket), (Exception ex) =>
		{
			Log.Error(ex, "Не удалось открыть экран QR-кода билета");
		});
	}

	private Task ShowCheck()
	{
		return Busy.Run(() => Navigation.ShowTicketCheck(Ticket.CheckUrl), (Exception ex) =>
		{
			Log.Error(ex, "Не удалось открыть экран чека билета");
		});
	}

	private Task Cancel()
	{
		return Busy.Run(async () =>
		{
			if (await _rep.Tickets.UpdateTicketAsCancellationRequested(Ticket.Id))
			{
				Ticket.State = 2;
				Update();
			}
		}, (Exception ex) =>
		{
			Log.Error(ex, "Не удалось отменить билет");
		});
	}
}
