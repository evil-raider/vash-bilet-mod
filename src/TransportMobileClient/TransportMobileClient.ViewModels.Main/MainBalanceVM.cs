using System;
using System.Threading.Tasks;
using System.Windows.Input;
using NLog;
using TransportMobileClient.Storage;
using TransportMobileClient.Utils;

namespace TransportMobileClient.ViewModels.Main;

public class MainBalanceVM : ViewModelBase
{
	private static readonly ILogger Log = Logs.Get<MainBalanceVM>();

	private readonly IUserDataStorage _userData;

	private readonly MainBalanceDepositInteractor _depositInteractor;

	private readonly ISendSbpSubscriptionToServerInteractor _sendSbpSubscriptionToServerInteractor;

	private readonly SqliteRepository _rep;

	private decimal _balance;

	private bool _canBuyTicket;

	private bool _isBalanceVisible;

	private bool _isSbpSubscriptionVisible;

	private bool _isSbpSubscriptionEnabled;

	public decimal Balance
	{
		get
		{
			return _balance;
		}
		private set
		{
			SetProperty(ref _balance, value, "Balance");
		}
	}

	public bool CanBuyTicket
	{
		get
		{
			return _canBuyTicket;
		}
		private set
		{
			SetProperty(ref _canBuyTicket, value, "CanBuyTicket");
		}
	}

	public bool IsBalanceVisible
	{
		get
		{
			return _isBalanceVisible;
		}
		private set
		{
			SetProperty(ref _isBalanceVisible, value, "IsBalanceVisible");
		}
	}

	public bool IsSbpSubscriptionVisible
	{
		get
		{
			return _isSbpSubscriptionVisible;
		}
		private set
		{
			SetProperty(ref _isSbpSubscriptionVisible, value, "IsSbpSubscriptionVisible");
		}
	}

	public bool IsSbpSubscriptionEnabled
	{
		get
		{
			return _isSbpSubscriptionEnabled;
		}
		set
		{
			SetSbpSubscriptionEnabledWithServerNotification(value);
		}
	}

	public ICommand ShowReplenishmentsCmd => new DelegateCommandAsync(ShowReplenishments);

	public ICommand DepositCmd => new DelegateCommandAsync(Deposit);

	public MainBalanceVM(CommonServices commonServices, IUserDataStorage userData, MainBalanceDepositInteractor depositInteractor, ISendSbpSubscriptionToServerInteractor sendSbpSubscriptionToServerInteractor, SqliteRepository rep)
		: base(commonServices)
	{
		_userData = userData;
		_depositInteractor = depositInteractor;
		_sendSbpSubscriptionToServerInteractor = sendSbpSubscriptionToServerInteractor;
		_rep = rep;
	}

	public void SetParentBusyVM(BusyVM busy)
	{
		Busy = busy;
		_depositInteractor.SetBusyVM(busy);
		_sendSbpSubscriptionToServerInteractor.SetBusyVM(busy);
	}

	public async Task Update(string phoneNumber, bool isRouteSelected, decimal amount, int customRegionId)
	{
		int num = ((customRegionId <= 0) ? (await _userData.GetRegionId()) : customRegionId);
		int regionId = num;
		bool flag = !isRouteSelected || !State.MainVM.Route.PayBySbp;
		if (flag)
		{
			flag = await _rep.Routes.HasEwalletCarrier(regionId);
		}
		IsBalanceVisible = flag;
		IsSbpSubscriptionVisible = !IsBalanceVisible & isRouteSelected;
		Balance = await _userData.GetWalletBalance(phoneNumber);
		UpdateCanBuyTicket(isRouteSelected, amount);
	}

	public void UpdateCanBuyTicket(bool isRouteSelected, decimal amount)
	{
		if (isRouteSelected)
		{
			CanBuyTicket = Balance >= amount;
		}
		else
		{
			CanBuyTicket = true;
		}
	}

	public async Task UpdateSbpSubscription()
	{
		if (!(State.MainVM.Route == null))
		{
			string phoneNumber = await _userData.GetVerifiedPhoneNumber();
			SetSbpSubscriptionEnabledNoServerNotification(await _rep.ActiveSbpSubscriptions.HasSubscription(phoneNumber, State.MainVM.Route.CarrierId));
		}
	}

	private async void SetSbpSubscriptionEnabledWithServerNotification(bool newValue)
	{
		if (await _sendSbpSubscriptionToServerInteractor.Invoke(newValue, State.MainVM.Route.CarrierId))
		{
			Log.Debug($"Синхронизация СБП-подписки успешно. Задаем новое значение IsSbpSubscriptionEnabled: {newValue}");
			SetSbpSubscriptionEnabledNoServerNotification(newValue);
		}
		else
		{
			Log.Debug($"Синхронизация СБП-подписки провалилась. Не меняем значение IsSbpSubscriptionEnabled: {IsSbpSubscriptionEnabled}");
			RaisePropertyChanged("IsSbpSubscriptionEnabled");
		}
	}

	private void SetSbpSubscriptionEnabledNoServerNotification(bool newValue)
	{
		SetProperty(ref _isSbpSubscriptionEnabled, newValue, "IsSbpSubscriptionEnabled");
	}

	private Task ShowReplenishments()
	{
		return Busy.Run(() => Navigation.ShowReplenishments(fromMenu: false), (Exception ex) =>
		{
			Log.Error(ex, "Ошибка открытия экрана истории пополнений");
		});
	}

	private Task Deposit()
	{
		return _depositInteractor.Invoke();
	}
}
