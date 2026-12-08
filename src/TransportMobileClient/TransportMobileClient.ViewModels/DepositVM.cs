using System;
using System.Runtime.ExceptionServices;
using System.Threading.Tasks;
using System.Windows.Input;
using NLog;
using Prism.Commands;
using Prism.Navigation;
using Server.Client;
using Server.Client.Models;
using TransportMobileClient.Events;
using TransportMobileClient.Storage;
using TransportMobileClient.Utils;

namespace TransportMobileClient.ViewModels;

public class DepositVM : ViewModelBase, IInitialize, IDestructible
{
	public static class Params
	{
		public const string Region = "Region";

		public const string Commission = "Commission";
	}

	private static readonly ILogger Log = Logs.Get<DepositVM>();

	private const int MinAmount = 10;

	private const int MaxAmount = 3000;

	private const decimal SbpCommission = 0m;

	private readonly IServerClient _server;

	private readonly IUserDataStorage _userData;

	private readonly SqliteRepository _rep;

	private readonly ISetAutoReplenishmentInteractor _setAutoReplenishmentInteractor;

	private readonly ILauncher _launcher;

	private readonly OpenSbpUrl _openSbpUrl;

	private readonly SubscriptionList _subscriptions;

	private decimal _bankCommission;

	private int _region;

	private string _amount;

	private bool _isAmountValid;

	private bool _isAutoReplenishmentVisible;

	private bool _isAutoReplenishmentEnabled;

	private string _url;

	private bool _canNavigate;

	private bool _isSbpPayment = true;

	private bool _isCardPayment;

	private decimal _commissionPercent;

	private decimal _bankCommissionPercent;

	private decimal _commissionSum;

	private const string SuccessUrl = "https://litepass.online/success";

	private const string RejectionUrl = "https://litepass.online/reject";

	public string Amount
	{
		get
		{
			return _amount;
		}
		set
		{
			SetProperty(ref _amount, value, OnAmountChanged, "Amount");
		}
	}

	public bool IsAmountValid
	{
		get
		{
			return _isAmountValid;
		}
		set
		{
			SetProperty(ref _isAmountValid, value, "IsAmountValid");
		}
	}

	public bool IsAutoReplenishmentVisible
	{
		get
		{
			return _isAutoReplenishmentVisible;
		}
		set
		{
			SetProperty(ref _isAutoReplenishmentVisible, value, "IsAutoReplenishmentVisible");
		}
	}

	public bool IsAutoReplenishmentEnabled
	{
		get
		{
			return _isAutoReplenishmentEnabled;
		}
		set
		{
			bool isAutoReplenishmentEnabled = _isAutoReplenishmentEnabled;
			if (SetProperty(ref _isAutoReplenishmentEnabled, value, "IsAutoReplenishmentEnabled"))
			{
				OnAutoReplenishmentEnabledChanged(isAutoReplenishmentEnabled, _isAutoReplenishmentEnabled);
			}
		}
	}

	public string Url
	{
		get
		{
			return _url;
		}
		private set
		{
			SetProperty(ref _url, value, "Url");
		}
	}

	public bool CanNavigate
	{
		get
		{
			return _canNavigate;
		}
		private set
		{
			SetProperty(ref _canNavigate, value, "CanNavigate");
		}
	}

	public bool IsSbpPayment
	{
		get
		{
			return _isSbpPayment;
		}
		set
		{
			SetProperty(ref _isSbpPayment, value, UpdateCommissionPercent, "IsSbpPayment");
		}
	}

	public bool IsCardPayment
	{
		get
		{
			return _isCardPayment;
		}
		set
		{
			SetProperty(ref _isCardPayment, value, UpdateCommissionPercent, "IsCardPayment");
		}
	}

	public decimal CommissionPercent
	{
		get
		{
			return _commissionPercent;
		}
		set
		{
			SetProperty(ref _commissionPercent, value, UpdateCommissionSum, "CommissionPercent");
		}
	}

	public decimal BankCommissionPercent
	{
		get
		{
			return _bankCommissionPercent;
		}
		set
		{
			SetProperty(ref _bankCommissionPercent, value, "BankCommissionPercent");
		}
	}

	public decimal CommissionSum
	{
		get
		{
			return _commissionSum;
		}
		set
		{
			SetProperty(ref _commissionSum, value, "CommissionSum");
		}
	}

	public ICommand SetSbpPaymentCmd => new DelegateCommand(SetSbpPayment);

	public ICommand SetCardPaymentCmd => new DelegateCommand(SetCardPayment);

	public ICommand DepositCmd => new DelegateCommandAsync(Deposit).ObservesCanExecute(() => IsAmountValid);

	public DepositVM(CommonServices commonServices, IServerClient server, IUserDataStorage userData, SqliteRepository rep, ISetAutoReplenishmentInteractor setAutoReplenishmentInteractor, ILauncher launcher, OpenSbpUrl openSbpUrl)
		: base(commonServices)
	{
		_server = server;
		_userData = userData;
		_rep = rep;
		_setAutoReplenishmentInteractor = setAutoReplenishmentInteractor;
		_launcher = launcher;
		_openSbpUrl = openSbpUrl;
		_setAutoReplenishmentInteractor.SetBusyVM(Busy);
		_subscriptions = SubscriptionList.New(Events.SubscribeUI((AutoReplenishmentFlagFromServerSaved _) =>
		{
			OnAutoReplenishmentFlagFromServerSaved();
		}));
	}

	public void Destroy()
	{
		_subscriptions.RemoveAll();
	}

	public async void Initialize(INavigationParameters parameters)
	{
		_bankCommission = parameters.GetValue<decimal>("Commission");
		_region = parameters.GetValue<int>("Region");
		BankCommissionPercent = _bankCommission;
		SetSbpPayment();
		await TryUpdateAutoReplenishment();
	}

	private async Task TryUpdateAutoReplenishment()
	{
		try
		{
			await SetAutoReplenishmentFromStorage();
		}
		catch (Exception exception)
		{
			Log.Error(exception, "Ошибка инициализации экрана пополнения");
		}
	}

	private async void OnAutoReplenishmentFlagFromServerSaved()
	{
		try
		{
			await SetAutoReplenishmentFromStorage();
		}
		catch (Exception exception)
		{
			Log.Error(exception, "Ошибка обработки сохранения флага автопополнения от сервера");
		}
	}

	private async Task SetAutoReplenishmentFromStorage()
	{
		bool? flag = await _userData.IsAutoReplenishmentEnabled();
		_isAutoReplenishmentVisible = flag.HasValue;
		_isAutoReplenishmentEnabled = flag == true;
		RaisePropertyChanged("IsAutoReplenishmentVisible");
		RaisePropertyChanged("IsAutoReplenishmentEnabled");
	}

	private void OnAmountChanged()
	{
		IsAmountValid = int.TryParse(Amount, out var result) && result != 0;
		UpdateCommissionSum();
	}

	private async void OnAutoReplenishmentEnabledChanged(bool oldValue, bool newValue)
	{
		if (!IsBusy)
		{
			try
			{
				await ShowBusy("Сохранение настройки автопополнения.\n\nПожалуйста, подождите...");
				await _setAutoReplenishmentInteractor.Run(newValue);
				await HideBusy();
			}
			catch (Exception ex)
			{
				string msg = ((ex is SaveException) ? ex.Message : "Ошибка сохранения настроек");
				Log.Error(ex, msg);
				SetProperty(ref _isAutoReplenishmentEnabled, oldValue, "OnAutoReplenishmentEnabledChanged");
				RaisePropertyChanged("IsAutoReplenishmentEnabled");
				await HideBusy();
				await Dialogs.ShowError(msg);
			}
		}
	}

	private void UpdateCommissionPercent()
	{
		if (IsSbpPayment)
		{
			CommissionPercent = 0m;
		}
		else
		{
			CommissionPercent = _bankCommission;
		}
	}

	private void UpdateCommissionSum()
	{
		if (!int.TryParse(Amount, out var result))
		{
			CommissionSum = 0m;
			return;
		}
		if (CommissionPercent == 0m)
		{
			CommissionSum = result;
			return;
		}
		decimal sum = (decimal)result + (decimal)result * CommissionPercent / 100m;
		CommissionSum = RoundToKop(sum);
	}

	private static decimal RoundToKop(decimal sum)
	{
		return decimal.Round(sum, 2, MidpointRounding.AwayFromZero);
	}

	private void SetSbpPayment()
	{
		IsSbpPayment = true;
		IsCardPayment = false;
	}

	private void SetCardPayment()
	{
		IsSbpPayment = false;
		IsCardPayment = true;
	}

	private async Task Deposit()
	{
		Exception obj = null;
		int num = 0;
		try
		{
			try
			{
				string text = TryConvertAmountToNumber(out var amount);
				if (!string.IsNullOrEmpty(text))
				{
					await Dialogs.ShowError(text);
					goto end_IL_0062;
				}
				bool isSbp = IsSbpPayment;
				bool isCardPayment = IsCardPayment;
				if (!isSbp && !isCardPayment)
				{
					await Dialogs.ShowError("Не выбран способ оплаты");
					goto end_IL_0062;
				}
				if (IsBusy)
				{
					goto end_IL_0062;
				}
				await Busy.Show("Начало оплаты...");
				StartReplenishmentRequest request = await CreateStartReplenishmentRq(amount, isSbp);
				StartReplenishmentResponse startReplenishmentResponse = await _server.StartReplenishment(request);
				if (startReplenishmentResponse.GateUrl == null)
				{
					Log.Error("Ошибка начала пополнения баланса GateUrl == null");
					string message = "Нет связи с сервером";
					await Dialogs.ShowError(message);
					goto end_IL_0062;
				}
				if (isSbp)
				{
					Log.Debug("Получена ссылка '" + startReplenishmentResponse.GateUrl + "' для пополнения баланса через СБП");
					await _openSbpUrl.Invoke(startReplenishmentResponse.GateUrl);
					await Navigation.GoBackAsync();
				}
				else
				{
					Url = startReplenishmentResponse.GateUrl;
					CanNavigate = true;
				}
				goto end_IL_0034;
				end_IL_0062:;
			}
			catch (Exception ex)
			{
				Log.Error(ex, "Ошибка начала пополнения баланса");
				string message2 = ((ex is ResponseErrorException ex2) ? ex2.ErrorDescription : "Нет связи с сервером");
				await Dialogs.ShowError(message2);
				goto end_IL_0034;
			}
			num = 1;
			end_IL_0034:;
		}
		catch (Exception obj2)
		{
			obj = obj2;
		}
		await Busy.Hide();
		Exception obj3 = obj;
		if (obj3 != null)
		{
			ExceptionDispatchInfo.Capture(obj3).Throw();
		}
		if (num != 1)
		{
		}
	}

	private async Task<StartReplenishmentRequest> CreateStartReplenishmentRq(int amount, bool isSbpPayment)
	{
		string phoneNumber = await _userData.GetVerifiedPhoneNumber();
		int tariffsFileVersion = await _rep.KeyValues.GetInt("TariffsFileVersion", -1);
		return new StartReplenishmentRequest
		{
			Amount = amount,
			ClientTransactionId = "1",
			DeviceTime = DateTimeOffset.Now,
			PhoneNumber = phoneNumber,
			TariffsFileVersion = tariffsFileVersion,
			Source = (isSbpPayment ? ReplenishmentSource.SBP : ReplenishmentSource.Card),
			RegionCode = _region,
			RedirectUrl = "https://vashbilet.online/app"
		};
	}

	private string TryConvertAmountToNumber(out int amount)
	{
		if (!int.TryParse(Amount, out amount))
		{
			return "Неверный формат суммы. Введите целое число.";
		}
		if (amount < 10)
		{
			return $"Введенная сумма меньше минимальной: {10}₽";
		}
		if (amount > 3000)
		{
			return $"Введенная сумма больше максимальной: {3000}₽";
		}
		amount *= 100;
		return string.Empty;
	}

	public bool ShouldCancelNavigationToUrl(string url)
	{
		if (!IsSuccess(url))
		{
			return IsRejection(url);
		}
		return true;
	}

	public async void OnUrlNavigating(string url)
	{
		_ = 3;
		try
		{
			Log.Debug("Navigating url=" + url);
			if (IsSuccess(url))
			{
				await Navigation.GoBackAndThrowOnError();
				await Dialogs.ShowInfo("Оплата прошла успешно, ожидайте пополнения счета");
			}
			else if (IsRejection(url))
			{
				await Navigation.GoBackAndThrowOnError();
				await Dialogs.ShowError("Оплата отклонена");
			}
		}
		catch (Exception exception)
		{
			Log.Error(exception, "Неожиданная ошибка OnUrlNavigating(" + url + ")");
		}
	}

	private static bool IsRejection(string url)
	{
		return url.StartsWith("https://litepass.online/reject");
	}

	private static bool IsSuccess(string url)
	{
		return url.StartsWith("https://litepass.online/success");
	}
}
