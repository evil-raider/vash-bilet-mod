using System;
using System.Threading.Tasks;
using NLog;
using Server.Client;
using Server.Client.Models;
using TransportMobileClient.Storage;
using TransportMobileClient.Utils;

namespace TransportMobileClient.ViewModels;

internal class SetAutoReplenishmentInteractor : InteractorBase, ISetAutoReplenishmentInteractor, IInteractorBase
{
	private static readonly ILogger Log = Logs.Get<SetAutoReplenishmentInteractor>();

	private readonly IUserDataStorage _userData;

	private readonly SqliteRepository _rep;

	private readonly IServerClient _server;

	private readonly IDeviceTime _deviceTime;

	public SetAutoReplenishmentInteractor(IUserDataStorage userData, SqliteRepository rep, IServerClient server, IDeviceTime deviceTime)
	{
		_userData = userData;
		_rep = rep;
		_server = server;
		_deviceTime = deviceTime;
	}

	public async Task Run(bool isAutoReplenishmentEnabled)
	{
		_ = 3;
		try
		{
			SetAutoReplenishmentRequest autoReplenishment = NewAutoReplenishmentRequest(isAutoReplenishmentEnabled, await _userData.GetVerifiedPhoneNumber(), await _rep.KeyValues.GetTariffsVersion(), _deviceTime.Now());
			await _server.SetAutoReplenishment(autoReplenishment);
			await _userData.SaveAutoReplenishmentEnabled(isAutoReplenishmentEnabled);
			Log.Debug($"Успешно задан флаг автопополнения: {isAutoReplenishmentEnabled}");
		}
		catch (ResponseErrorException ex)
		{
			throw new SaveException(ex.Message, ex);
		}
		catch (Exception innerException)
		{
			throw new SaveException("Ошибка изменения настройки автопополнения. Проверьте Интернет соединение и повторите попытку.", innerException);
		}
	}

	private static SetAutoReplenishmentRequest NewAutoReplenishmentRequest(bool isAutoReplenishmentEnabled, string phoneNumber, int tariffsFileVer, DateTimeOffset now)
	{
		return new SetAutoReplenishmentRequest
		{
			UseAutoReplenishment = isAutoReplenishmentEnabled,
			PhoneNumber = phoneNumber,
			DeviceTime = now,
			TariffsFileVersion = tariffsFileVer
		};
	}
}
