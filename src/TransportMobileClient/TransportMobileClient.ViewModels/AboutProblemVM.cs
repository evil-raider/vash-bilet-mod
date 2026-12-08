using System;
using System.Threading.Tasks;
using System.Windows.Input;
using NLog;
using Server.Client;
using Server.Client.Models;
using TransportMobileClient.Services.DeviceMetrics;
using TransportMobileClient.Services.Support;
using TransportMobileClient.Storage;
using TransportMobileClient.Utils;

namespace TransportMobileClient.ViewModels;

public class AboutProblemVM : ViewModelBase
{
	private static readonly ILogger Log = Logs.Get<AboutProblemVM>();

	private readonly ILogsReader _logsReader;

	private readonly IServerClient _server;

	private readonly IDeviceMetricsProvider _deviceMetrics;

	private readonly IUserDataStorage _userDataStorage;

	private readonly SqliteRepository _rep;

	private string _messageBody;

	private bool _canSend;

	private int _messageBodyLength;

	public string MessageBody
	{
		get
		{
			return _messageBody;
		}
		set
		{
			SetProperty(ref _messageBody, value, "MessageBody");
			MessageBodyLength = _messageBody.Length;
			CanSend = !string.IsNullOrEmpty(MessageBody);
		}
	}

	public bool CanSend
	{
		get
		{
			return _canSend;
		}
		set
		{
			SetProperty(ref _canSend, value, "CanSend");
		}
	}

	public int MessageBodyLength
	{
		get
		{
			return _messageBodyLength;
		}
		set
		{
			SetProperty(ref _messageBodyLength, value, "MessageBodyLength");
		}
	}

	public int MaxMessageBodyLength => 128;

	public ICommand SendCmd => new DelegateCommandAsync(Send).ObservesCanExecute(() => CanSend);

	public AboutProblemVM(CommonServices commonServices, ILogsReader logsReader, IServerClient server, IDeviceMetricsProvider deviceMetrics, IUserDataStorage userDataStorage, SqliteRepository rep)
		: base(commonServices)
	{
		_logsReader = logsReader;
		_server = server;
		_deviceMetrics = deviceMetrics;
		_userDataStorage = userDataStorage;
		_rep = rep;
	}

	private async Task Send()
	{
		if (!IsBusy)
		{
			try
			{
				await ShowBusy("Отправляем обращение на сервер...");
				await SendProblemAndLogs();
				await HideBusy();
				await Dialogs.ShowInfo("Сообщение отправлено." + Environment.NewLine + "Для получения ответа разработчика просьба использовать телеграм-канал VashBilet.");
				await Navigation.ShowMain(showChooseRegion: false);
			}
			catch (ResponseErrorException ex)
			{
				Log.Error(ex, "Ошибка отправки обращения на сервер");
				await HideBusy();
				await Dialogs.ShowError(ex.ErrorDescription);
			}
			catch (Exception exception)
			{
				Log.Error(exception, "Ошибка отправки обращения на сервер");
				await HideBusy();
				await Dialogs.ShowError("Нет связи с сервером");
			}
		}
	}

	private async Task SendProblemAndLogs()
	{
		byte[] logs = await _logsReader.ReadZipped();
		string deviceId = await _userDataStorage.GetDeviceId();
		string phoneNumber = await _userDataStorage.GetVerifiedPhoneNumber();
		int tariffsFileVersion = await _rep.KeyValues.GetTariffsVersion();
		await _server.SendProblemAndLogInfo(new SendProblemAndLogInfoRequest
		{
			PhoneNumber = phoneNumber,
			DeviceTime = DateTimeOffset.Now,
			TariffsFileVersion = tariffsFileVersion,
			Description = MessageBody,
			LogFileSize = logs.Length,
			DeviceData = _deviceMetrics.Get(deviceId)
		}, logs);
	}
}
