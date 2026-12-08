using System;
using System.Threading.Tasks;
using System.Windows.Input;
using NLog;
using Prism.Navigation;
using Server.Client;
using Server.Client.Models;
using TransportMobileClient.Services.DeviceMetrics;
using TransportMobileClient.Storage;
using TransportMobileClient.Utils;
using TransportMobileClient.ViewModels;

namespace TransportMobileClient.Features.Registration.PhoneVerification;

public class PhoneVerificationVM : ViewModelBase, IInitializeAsync
{
	public static readonly string SmsWaitingMsg = "На указанный номер направлено СМС сообщение с кодом подтверждения. Пожалуйста, дождитесь СМС и введите код для подтверждения регистрации." + Environment.NewLine + "Время отправки может составлять до 3-х минут.";

	private static readonly ILogger Log = Logs.Get<PhoneVerificationVM>();

	private readonly ITestFlagStorage _testFlag;

	private readonly IRsaKeyGenerator _rsaKeyGenerator;

	private readonly IRegistrationInteractor _regInteractor;

	private readonly IUserDataStorage _userDataStorage;

	private readonly IServerClient _server;

	private readonly IDeviceMetricsProvider _deviceMetricsProvider;

	private readonly string _deviceId = Guid.NewGuid().ToString("N");

	private string _phoneNumber;

	private string _code;

	private bool _canGetCode;

	private bool _canSkipCode;

	private bool _canRegister;

	private bool _isPhoneValid;

	private bool _isCodeRequested;

	private bool _isCodeValid;

	private bool _isLicenseRead;

	private string _lastCodeReceivedFor;

	public string PhoneNumber
	{
		get
		{
			return _phoneNumber;
		}
		set
		{
			SetProperty(ref _phoneNumber, value, "PhoneNumber");
			IsCodeRequested = _lastCodeReceivedFor == value;
			Update();
		}
	}

	public string Code
	{
		get
		{
			return _code;
		}
		set
		{
			SetProperty(ref _code, value, "Code");
			Update();
		}
	}

	public bool CanGetCode
	{
		get
		{
			return _canGetCode;
		}
		private set
		{
			SetProperty(ref _canGetCode, value, "CanGetCode");
		}
	}

	public bool CanSkipCode
	{
		get
		{
			return _canSkipCode;
		}
		private set
		{
			SetProperty(ref _canSkipCode, value, "CanSkipCode");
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

	public bool IsCodeRequested
	{
		get
		{
			return _isCodeRequested;
		}
		private set
		{
			SetProperty(ref _isCodeRequested, value, "IsCodeRequested");
		}
	}

	public bool IsCodeValid
	{
		get
		{
			return _isCodeValid;
		}
		private set
		{
			SetProperty(ref _isCodeValid, value, OnCodeValidChanged, "IsCodeValid");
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

	public ICommand GetCodeCmd => new DelegateCommandAsync(GetCode).ObservesCanExecute(() => CanGetCode);

	public ICommand ShowLicenseCmd => new DelegateCommandAsync(ShowLicense);

	public ICommand SkipCodeCmd => new DelegateCommandAsync(SkipCode).ObservesCanExecute(() => CanSkipCode);

	public event Action ValidCodeEntered = () =>
	{
	};

	public PhoneVerificationVM(CommonServices commonServices, IUserDataStorage userDataStorage, IServerClient server, IDeviceMetricsProvider deviceMetricsProvider, ITestFlagStorage testFlag, IRsaKeyGenerator rsaKeyGenerator, IRegistrationInteractor regInteractor)
		: base(commonServices)
	{
		_userDataStorage = userDataStorage;
		_server = server;
		_deviceMetricsProvider = deviceMetricsProvider;
		_testFlag = testFlag;
		_rsaKeyGenerator = rsaKeyGenerator;
		_regInteractor = regInteractor;
		PhoneNumber = State.PhoneVerificationVM.PhoneNumber ?? string.Empty;
		Code = State.PhoneVerificationVM.Code ?? string.Empty;
		IsCodeRequested = State.PhoneVerificationVM.IsCodeRequested;
		IsLicenseRead = State.PhoneVerificationVM.IsLicenseRead;
	}

	public async Task InitializeAsync(INavigationParameters parameters)
	{
		PhoneNumber = parameters.GetValue<string>("PhoneNumber");
		IsLicenseRead = parameters.GetValue<bool>("IsLicenseRead");
		await Update();
	}

	private void OnCodeValidChanged()
	{
		if (IsCodeValid)
		{
			ValidCodeEntered();
		}
	}

	private async Task Register()
	{
		if (!IsBusy)
		{
			try
			{
				await Busy.Show("Завершение регистрации...");
				string fullPhoneNumber = GetFullPhoneNumber();
				RegisterNewDeviceResponse response = await _server.ConfirmRegistration(new ConfirmRegistrationRequest
				{
					PhoneNumber = fullPhoneNumber,
					ConfirmationCode = Code,
					DeviceTime = DateTimeOffset.Now,
					TariffsFileVersion = -1
				});
				await _userDataStorage.SaveVerifiedPhoneNumber(GetFullPhoneNumber(), response.ServerId, _deviceId, response.ReRegisterTimes);
				await _regInteractor.ShowSuccessfulRegistrationMessage(response.OldLitepassUser, response.ReRegisterTimes);
				State.ResetPhoneVerification();
				await Navigation.ShowMain(showChooseRegion: true);
				await Update();
				await Busy.Hide();
			}
			catch (ResponseErrorException ex)
			{
				Log.Error(ex, "Ошибка регистрации");
				await Busy.Hide();
				string responseErrorMessage = GetResponseErrorMessage(ex);
				await Dialogs.ShowError(responseErrorMessage);
			}
			catch (Exception exception)
			{
				Log.Error(exception, "Ошибка регистрации");
				await Busy.Hide();
				await Dialogs.ShowError("Нет связи с сервером");
			}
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

	private async Task GetCode()
	{
		if (!IsBusy)
		{
			try
			{
				await Busy.Show("Запрос кода для подтверждения телефона...");
				(string, string) tuple = await _rsaKeyGenerator.Generate();
				string publicKey = tuple.Item1;
				string privateKey = tuple.Item2;
				bool testMode = IsTestMode();
				await _testFlag.SetTestMode(testMode);
				await _userDataStorage.SaveUnverifiedPhoneNumber(PhoneNumber);
				await _userDataStorage.SaveSignatureKey(privateKey);
				await _server.RegisterNewDevice(new RegisterNewDeviceRequest
				{
					PublicKey = publicKey,
					PhoneNumber = GetFullPhoneNumber(),
					DeviceTime = DateTimeOffset.Now,
					DeviceData = _deviceMetricsProvider.Get(_deviceId)
				});
				await Busy.Hide();
				await Dialogs.ShowInfo(SmsWaitingMsg);
				IsCodeRequested = true;
				_lastCodeReceivedFor = PhoneNumber;
				await Update();
			}
			catch (ResponseErrorException ex)
			{
				Log.Error(ex, "Ошибка получения кода подтверждения");
				await Busy.Hide();
				string responseErrorMessage = GetResponseErrorMessage(ex);
				await Dialogs.ShowError(responseErrorMessage);
			}
			catch (Exception exception)
			{
				Log.Error(exception, "Ошибка получения кода подтверждения");
				await Busy.Hide();
				await Dialogs.ShowError("Нет связи с сервером");
			}
		}
	}

	private Task ShowLicense()
	{
		return Busy.Run(Navigation.ShowLicense, (Exception ex) =>
		{
			Log.Error(ex, "Не удалось открыть экран с лицензией");
		});
	}

	private Task SkipCode()
	{
		return Busy.Run(async () =>
		{
			PhoneNumber = await _userDataStorage.GetUnverifiedPhoneNumber();
			IsLicenseRead = true;
			IsCodeRequested = true;
			_lastCodeReceivedFor = PhoneNumber;
			await Update();
		}, (Exception ex) =>
		{
			Log.Error(ex, "");
		});
	}

	private async Task Update()
	{
		CanGetCode = CanGetCodeImpl();
		CanRegister = CanRegisterImpl();
		CanSkipCode = await CanSkipCodeImpl();
		IsPhoneValid = IsPhoneValidImpl();
		IsCodeValid = IsCodeValidImpl();
		State.PhoneVerificationVM.PhoneNumber = PhoneNumber;
		State.PhoneVerificationVM.Code = Code;
		State.PhoneVerificationVM.IsCodeRequested = IsCodeRequested;
		State.PhoneVerificationVM.IsLicenseRead = IsLicenseRead;
	}

	private bool CanGetCodeImpl()
	{
		if (IsPhoneValidImpl() && !IsCodeValidImpl())
		{
			return IsLicenseRead;
		}
		return false;
	}

	private bool CanRegisterImpl()
	{
		if (IsPhoneValidImpl() && IsCodeValidImpl())
		{
			return IsLicenseRead;
		}
		return false;
	}

	private async Task<bool> CanSkipCodeImpl()
	{
		return await _userDataStorage.HasUnverifiedPhoneNumber() && !IsCodeRequested;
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

	private bool IsCodeValidImpl()
	{
		string code = Code;
		if (code == null)
		{
			return false;
		}
		return code.Length == 6;
	}
}
