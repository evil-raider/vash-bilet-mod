using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;
using NLog;
using Server.Client;
using Server.Client.Models;
using TransportMobileClient.Services.Workers;
using TransportMobileClient.Storage;
using TransportMobileClient.Utils;

namespace TransportMobileClient.ViewModels;

public class AccountClosingVM : ViewModelBase
{
	private static readonly ILogger Log = Logs.Get<AccountClosingVM>();

	private readonly IServerClient _server;

	private readonly IUserDataStorage _userDataStorage;

	private readonly SqliteRepository _rep;

	private readonly IUserDataStorage _userData;

	private readonly IBackgroundTaskManagerActor _worker;

	public ICommand SendCmd => new DelegateCommandAsync(Send);

	public AccountClosingVM(CommonServices commonServices, IServerClient server, IUserDataStorage userDataStorage, SqliteRepository rep, IUserDataStorage userData, IBackgroundTaskManagerActor worker)
		: base(commonServices)
	{
		_server = server;
		_userDataStorage = userDataStorage;
		_rep = rep;
		_userData = userData;
		_worker = worker;
	}

	private async Task Send()
	{
		if (IsBusy)
		{
			return;
		}
		try
		{
			if (!(await Dialogs.AskYesNo("Вы действительно хотите закрыть аккаунту и вывести средства?")))
			{
				return;
			}
			await ShowBusy("Производится закрытие аккаунта...");
			await SendProblemAndLogs();
			await Logout();
			await Dialogs.ShowInfo("Ваш аккаунт закрыт." + Environment.NewLine + "Благодарим за использование мобильного приложения Ваш Билет.");
		}
		catch (ResponseErrorException ex)
		{
			Log.Error(ex, "Ошибка закрытия аккаунта");
			await HideBusy();
			await Dialogs.ShowError(ex.ErrorDescription);
		}
		catch (Exception exception)
		{
			Log.Error(exception, "Ошибказакрытия аккаунта");
			await HideBusy();
			await Dialogs.ShowError("Нет связи с сервером");
		}
	}

	private async Task Logout()
	{
		Log.Debug("Logout(): stopping background services");
		_worker.Stop();
		await _userData.ClearUserData();
		await _rep.Replenishments.DeleteAll();
		State.ResetMain();
		await HideBusy();
		await Navigation.ShowPhoneVerification();
	}

	private async Task SendProblemAndLogs()
	{
		string phoneNumber = await _userDataStorage.GetVerifiedPhoneNumber();
		int tariffsFileVersion = await _rep.KeyValues.GetTariffsVersion();
		await _server.CloseAccount(new CloseAccountRequest
		{
			PhoneNumber = phoneNumber,
			DeviceTime = DateTimeOffset.Now,
			TariffsFileVersion = tariffsFileVersion,
			MessageFromUser = "ХВАТИТ!!!1!"
		}, CancellationToken.None);
	}
}
