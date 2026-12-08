using System;
using System.Threading.Tasks;
using System.Windows.Input;
using NLog;
using Prism.AppModel;
using Server.Client;
using Server.Client.Models;
using TransportMobileClient.Services;
using TransportMobileClient.Services.DeviceMetrics;
using TransportMobileClient.Storage;
using TransportMobileClient.Utils;
using TransportMobileClient.ViewModels;

namespace TransportMobileClient.Features.Registration.TelegramPhoneVerification;

public class TelegramPhoneVerificationVM : ViewModelBase, IApplicationLifecycleAware, IPageLifecycleAware
{
	private static readonly ILogger Log = Logs.Get<TelegramPhoneVerificationVM>();

	private readonly ITestFlagStorage _testFlag;

	private readonly IRsaKeyGenerator _rsaKeyGenerator;

	private readonly ILauncher _launcher;

	private readonly IRegistrationInteractor _regInteractor;

	private readonly IKeyboard _keyboard;

	private readonly IUserDataStorage _userDataStorage;

	private readonly IServerClient _server;

	private readonly IDeviceMetricsProvider _deviceMetricsProvider;

	private readonly string _deviceId = Guid.NewGuid().ToString("N");

	private string _phoneNumber;

	private bool _canRegister;

	private bool _isPhoneValid;

	private bool _isLicenseRead;

	private bool _onAppreaingChecked;

	public string PhoneNumber
	{
		get
		{
			return _phoneNumber;
		}
		set
		{
			SetProperty(ref _phoneNumber, value, "PhoneNumber");
			Update();
		}
	}

	public bool CanRegister
	{
		get
		{
			return _canRegister;
		}
		private set
		{
			SetProperty(ref _canRegister, value, "CanRegister");
		}
	}

	public bool IsPhoneValid
	{
		get
		{
			return _isPhoneValid;
		}
		private set
		{
			SetProperty(ref _isPhoneValid, value, "IsPhoneValid");
		}
	}

	public bool IsLicenseRead
	{
		get
		{
			return _isLicenseRead;
		}
		set
		{
			SetProperty(ref _isLicenseRead, value, "IsLicenseRead");
			Update();
		}
	}

	public ICommand RegisterCmd => new DelegateCommandAsync(Register).ObservesCanExecute(() => CanRegister);

	public ICommand SkipTelegramCmd => new DelegateCommandAsync(SkipTelegram);

	public ICommand ShowLicenseCmd => new DelegateCommandAsync(ShowLicense);

	public TelegramPhoneVerificationVM(CommonServices commonServices, IUserDataStorage userDataStorage, IServerClient server, IDeviceMetricsProvider deviceMetricsProvider, ITestFlagStorage testFlag, IRsaKeyGenerator rsaKeyGenerator, ILauncher launcher, IRegistrationInteractor regInteractor, IKeyboard keyboard)
		: base(commonServices)
	{
		_userDataStorage = userDataStorage;
		_server = server;
		_deviceMetricsProvider = deviceMetricsProvider;
		_testFlag = testFlag;
		_rsaKeyGenerator = rsaKeyGenerator;
		_launcher = launcher;
		_regInteractor = regInteractor;
		_keyboard = keyboard;
		PhoneNumber = State.TelegramPhoneVerificationVM.PhoneNumber ?? string.Empty;
		IsLicenseRead = State.TelegramPhoneVerificationVM.IsLicenseRead;
		Update();
	}

	public async Task CheckStatus()
	{
		try
		{
			await Busy.Show("Проверка статуса регистрации...");
			TelegramRegInfo telegramLink = await _userDataStorage.GetTelegramLink();
			if (telegramLink == null)
			{
				await Busy.Hide();
				return;
			}
			RegisterTelegramLinkStatusResponse response = await _server.RegisterTelegramLinkStatus(new RegisterTelegramLinkStatusRequest
			{
				PhoneNumber = telegramLink.PhoneNumber,
				TelegramRegisterLink = telegramLink.Link,
				DeviceTime = DateTimeOffset.Now,
				TariffsFileVersion = -1
			});
			if (response.LinkStatus == TelegramRegistrationStatusEnm.New)
			{
				await Busy.Hide();
				await Dialogs.ShowError(response.LinkStatusDescription);
				return;
			}
			if (response.LinkStatus == TelegramRegistrationStatusEnm.Expired || response.LinkStatus == TelegramRegistrationStatusEnm.DifferentPhone)
			{
				await _userDataStorage.DeleteTelegramLink();
				await Busy.Hide();
				await Dialogs.ShowError(response.LinkStatusDescription);
				return;
			}
			await _userDataStorage.SaveVerifiedPhoneNumber(telegramLink.PhoneNumber, response.ServerId, _deviceId, response.ReRegisterTimes);
			await _regInteractor.ShowSuccessfulRegistrationMessage(response.OldLitepassUser, response.ReRegisterTimes);
			State.ResetTelegramPhoneVerification();
			await Navigation.ShowMain(showChooseRegion: true);
			await Busy.Hide();
		}
		catch (ResponseErrorException ex)
		{
			Log.Error(ex, "Ошибка проверки статуса ссылки на Telegram");
			await Busy.Hide();
			string responseErrorMessage = GetResponseErrorMessage(ex);
			await Dialogs.ShowError(responseErrorMessage);
		}
		catch (Exception exception)
		{
			Log.Error(exception, "Ошибка проверки статуса ссылки на Telegram");
			await Busy.Hide();
			await Dialogs.ShowError("Нет связи с сервером");
		}
	}

	private async Task Register()
	{
		if (!IsBusy)
		{
			try
			{
				await Busy.Show("Запрос ссылки для Телеграм...");
				(string, string) tuple = await _rsaKeyGenerator.Generate();
				string publicKey = tuple.Item1;
				string privateKey = tuple.Item2;
				bool testMode = IsTestMode();
				await _testFlag.SetTestMode(testMode);
				await _userDataStorage.SaveSignatureKey(privateKey);
				string fullPhoneNumber = GetFullPhoneNumber();
				RegisterTelegramNewDeviceResponse rs = await _server.RegisterTelegramNewDevice(new RegisterNewDeviceRequest
				{
					PublicKey = publicKey,
					PhoneNumber = fullPhoneNumber,
					DeviceTime = DateTimeOffset.Now,
					DeviceData = _deviceMetricsProvider.Get(_deviceId)
				});
				await _userDataStorage.SaveTelegramLink(rs.TelegramRegisterLink, fullPhoneNumber);
				await _launcher.OpenAsync(rs.TelegramRegisterLink);
				await Busy.Hide();
				Update();
			}
			catch (ResponseErrorException ex)
			{
				Log.Error(ex, "Ошибка получения ссылки на Telegram");
				await Busy.Hide();
				string responseErrorMessage = GetResponseErrorMessage(ex);
				await Dialogs.ShowError(responseErrorMessage);
			}
			catch (Exception exception)
			{
				Log.Error(exception, "Ошибка получения ссылки на Telegram");
				await Busy.Hide();
				await Dialogs.ShowError("Нет связи с сервером");
			}
		}
	}

	private async Task SkipTelegram()
	{
		try
		{
			await Navigation.ShowOldPhoneVerification(PhoneNumber, IsLicenseRead);
		}
		catch (Exception exception)
		{
			Log.Error(exception, "Ошибка открытия старого окна регистрации");
		}
	}

	private static string GetResponseErrorMessage(ResponseErrorException ex)
	{
		return ex.ErrorDescription;
	}

	private bool IsTestMode()
	{
		return PhoneNumber.StartsWith("0");
	}

	private string GetFullPhoneNumber()
	{
		if (IsTestMode() && !PhoneNumber.StartsWith("000"))
		{
			return "+79" + PhoneNumber.Substring(1).Replace(" ", "").Replace("-", "");
		}
		return "+7" + PhoneNumber.Replace(" ", "").Replace("-", "");
	}

	private Task ShowLicense()
	{
		return Busy.Run(Navigation.ShowLicense, (Exception ex) =>
		{
			Log.Error(ex, "Не удалось открыть экран с лицензией");
		});
	}

	private void Update()
	{
		CanRegister = CanRegisterImpl();
		IsPhoneValid = IsPhoneValidImpl();
		State.TelegramPhoneVerificationVM.PhoneNumber = PhoneNumber;
		State.TelegramPhoneVerificationVM.IsLicenseRead = IsLicenseRead;
	}

	private bool CanRegisterImpl()
	{
		if (IsPhoneValidImpl())
		{
			return IsLicenseRead;
		}
		return false;
	}

	private bool IsPhoneValidImpl()
	{
		string phoneNumber = PhoneNumber;
		if (phoneNumber == null)
		{
			return false;
		}
		return phoneNumber.Replace(" ", "").Replace("-", "").Length == 10;
	}

	public void OnResume()
	{
		CheckStatus();
	}

	public void OnSleep()
	{
	}

	public void OnAppearing()
	{
		_keyboard.HideKeyboard();
		if (!_onAppreaingChecked)
		{
			_onAppreaingChecked = true;
			CheckStatus();
		}
	}

	public void OnDisappearing()
	{
	}
}
