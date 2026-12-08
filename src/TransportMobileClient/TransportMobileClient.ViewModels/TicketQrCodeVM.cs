using System;
using NLog;
using Prism.Navigation;
using TransportMobileClient.Storage;
using TransportMobileClient.Utils;

namespace TransportMobileClient.ViewModels;

public class TicketQrCodeVM : ViewModelBase, IInitialize
{
	private static readonly ILogger Log = Logs.Get<TicketQrCodeVM>();

	private Ticket _ticket;

	private string _orgName;

	private string _orderNumber;

	private string _serialNumber;

	private DateTimeOffset _dateStart;

	private string _routeName;

	private string _vehicleId;

	private decimal _price;

	private string _qrCode;

	private TicketStates _ticketState;

	private bool _isAmountVisible;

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

	public string QrCode
	{
		get
		{
			return _qrCode;
		}
		set
		{
			SetProperty(ref _qrCode, value, "QrCode");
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

	public TicketQrCodeVM(CommonServices commonServices)
		: base(commonServices)
	{
	}

	public void Initialize(INavigationParameters ps)
	{
		try
		{
			_ticket = ps.GetValue<Ticket>("Ticket");
			UpdateQrCode();
			OrgName = _ticket.OrganizationName;
			OrderNumber = _ticket.OrderNumber.ToString().PadLeft(6, '0');
			SerialNumber = _ticket.GetMaskedSerialNumber();
			DateStart = _ticket.DateStart.ToLocalTime();
			RouteName = _ticket.RouteName;
			VehicleId = _ticket.VehicleId;
			Price = _ticket.Price;
			TicketState = _ticket.GetTicketState(DeviceTime.Now());
			IsAmountVisible = _ticket.IsShort || _ticket.IsPassForBuying;
		}
		catch (Exception exception)
		{
			Log.Fatal(exception, "Не удалось выполнить инициализацию экрана QR-кода билета");
		}
	}

	private void UpdateQrCode()
	{
		Ticket ticket = _ticket;
		QrCode = $"BQR:01;{ticket.OrderNumber};{ticket.SerialNumber};{ticket.DateStart.ToLocalTime():dd.MM.yyyy HH:mm};{ticket.Price.Formatted()};{ticket.PictureColorId}_{ticket.PictureId};ABCD";
	}
}
