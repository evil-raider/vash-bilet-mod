using System;
using System.Windows.Input;
using Prism.Commands;
using Prism.Navigation;
using Xamarin.Forms;

namespace TransportMobileClient.ViewModels;

public class TicketSymbolDemoVM(CommonServices commonServices) : ViewModelBase(commonServices), IInitialize
{
	private int _currentSymbolName = -1;

	private string[] _symbolNames;

	private int _currentSymbolColor = -1;

	private string[] _symbolColorNames;

	private bool _isTicketProcessing;

	private bool _isDynamicCodeVisible;

	private string _orgName;

	private string _orderNumber;

	private string _serialNumber;

	private DateTimeOffset _dateStart;

	private string _routeName;

	private string _startBusStop;

	private string _endBusStop;

	private string _vehicleId;

	private decimal _price;

	private bool _isDynamicCodeBold;

	private string _dynamicCode;

	private string _dynamicCodeName;

	private string _dynamicColorName;

	private Color _dynamicCodeColor;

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

	public string DynamicCodeName
	{
		get
		{
			return _dynamicCodeName;
		}
		private set
		{
			SetProperty(ref _dynamicCodeName, value, "DynamicCodeName");
		}
	}

	public string DynamicColorName
	{
		get
		{
			return _dynamicColorName;
		}
		private set
		{
			SetProperty(ref _dynamicColorName, value, "DynamicColorName");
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

	public ICommand UpdateSymbolCodeCmd => new DelegateCommand(UpdateSymbolCode);

	public ICommand UpdateSymbolColorCmd => new DelegateCommand(UpdateSymbolColor);

	public void Initialize(INavigationParameters ps)
	{
		OrgName = "МУП \"Липецкпассажиртранс\"";
		OrderNumber = "0000006";
		SerialNumber = "9266970000-25";
		DateStart = new DateTimeOffset(2019, 4, 23, 17, 21, 0, TimeSpan.FromHours(3.0)).ToLocalTime();
		RouteName = "№36 Ж/д вокзал - Гипермаркет Аршан";
		StartBusStop = null;
		EndBusStop = null;
		VehicleId = "А777АА777";
		Price = 19m;
		IsTicketProcessing = false;
		IsDynamicCodeVisible = true;
		(string, bool) dynamicCodeSymbol = GetDynamicCodeSymbol();
		DynamicCode = dynamicCodeSymbol.Item1;
		IsDynamicCodeBold = dynamicCodeSymbol.Item2;
		DynamicCodeColor = GetDynamicCodeColor();
	}

	private (string symbol, bool isBold) GetDynamicCodeSymbol()
	{
		if (_symbolNames == null)
		{
			_symbolNames = TicketSymbolNameToRepresentationMap.GetAllNames();
		}
		_currentSymbolName++;
		if (_currentSymbolName >= _symbolNames.Length)
		{
			_currentSymbolName = 0;
		}
		DynamicCodeName = _symbolNames[_currentSymbolName];
		return TicketVM.GetDynamicCodeSymbol(DynamicCodeName);
	}

	private Color GetDynamicCodeColor()
	{
		if (_symbolColorNames == null)
		{
			_symbolColorNames = TicketSymbolNameToColorMap.GetAllNames();
		}
		_currentSymbolColor++;
		if (_currentSymbolColor >= _symbolColorNames.Length)
		{
			_currentSymbolColor = 0;
		}
		DynamicColorName = _symbolColorNames[_currentSymbolColor];
		return TicketVM.GetDynamicCodeColor(DynamicColorName);
	}

	private void UpdateSymbolCode()
	{
		(DynamicCode, IsDynamicCodeBold) = GetDynamicCodeSymbol();
	}

	private void UpdateSymbolColor()
	{
		DynamicCodeColor = GetDynamicCodeColor();
	}
}
