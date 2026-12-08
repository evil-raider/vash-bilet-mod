using System;
using System.Windows.Input;
using TransportMobileClient.Storage;

namespace TransportMobileClient.ViewModels.Main;

public class MainBuyPassVM : ViewModelBase
{
	private const string PassImage = "resource://TransportMobileClient.Resources.PassPay.svg";

	private const string SbpImage = "resource://TransportMobileClient.Resources.SbpWhiteNoText.svg";

	private readonly IMainBuyPassInteractor _buyPassInteractor;

	private Pass _passForBuying;

	private bool _isVisible;

	private string _info;

	private decimal _price;

	private string _imagePath;

	public bool IsVisible
	{
		get
		{
			return _isVisible;
		}
		private set
		{
			SetProperty(ref _isVisible, value, "IsVisible");
			IsVisibleChanged?.Invoke();
		}
	}

	public string Info
	{
		get
		{
			return _info;
		}
		private set
		{
			SetProperty(ref _info, value, "Info");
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

	public string ImagePath
	{
		get
		{
			return _imagePath;
		}
		private set
		{
			SetProperty(ref _imagePath, value, "ImagePath");
		}
	}

	public ICommand BuyPassCmd => new DelegateCommandAsync(() => _buyPassInteractor.Run(State.MainVM.RouteState, _passForBuying, TicketVmActionOnConfirmation.Back, DateTimeOffset.Now));

	public event Action IsVisibleChanged;

	public MainBuyPassVM(CommonServices commonServices, IMainBuyPassInteractor buyPassInteractor)
		: base(commonServices)
	{
		_buyPassInteractor = buyPassInteractor;
	}

	public void SetParentBusyVM(BusyVM busy)
	{
		Busy = busy;
		_buyPassInteractor.SetBusyVM(busy);
	}

	public void SetPassForBuying(Pass passForBuying)
	{
		_passForBuying = passForBuying;
	}

	public void Update()
	{
		bool flag = _passForBuying != null;
		if (flag)
		{
			Info = _passForBuying.Name;
			Price = _passForBuying.Price;
		}
		IsVisible = flag;
	}

	public void Update(decimal balance)
	{
		if (IsVisible)
		{
			ImagePath = ((balance < _passForBuying.Price || _passForBuying.PayBySbp) ? "resource://TransportMobileClient.Resources.SbpWhiteNoText.svg" : "resource://TransportMobileClient.Resources.PassPay.svg");
		}
	}
}
