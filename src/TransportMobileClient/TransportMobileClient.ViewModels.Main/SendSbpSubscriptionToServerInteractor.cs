using System;
using System.Threading.Tasks;
using NLog;
using Server.Client;
using Server.Client.Models.DirectPayment;
using TransportMobileClient.Storage;
using TransportMobileClient.Utils;

namespace TransportMobileClient.ViewModels.Main;

public class SendSbpSubscriptionToServerInteractor : InteractorBase, ISendSbpSubscriptionToServerInteractor, IInteractorBase
{
	private static readonly ILogger Log = Logs.Get<SendSbpSubscriptionToServerInteractor>();

	private readonly IServerClient _server;

	private readonly IDeviceTime _deviceTime;

	private readonly IUserDataStorage _userData;

	private readonly ILauncher _launcher;

	private readonly IAppDialogService _dialogs;

	private readonly KeyValueRepository _keyValueRep;

	private readonly OpenSbpUrl _openSbpUrl;

	public SendSbpSubscriptionToServerInteractor(IServerClient server, IDeviceTime deviceTime, IUserDataStorage userData, ILauncher launcher, IAppDialogService dialogs, KeyValueRepository keyValueRep, OpenSbpUrl openSbpUrl)
	{
		_server = server;
		_deviceTime = deviceTime;
		_userData = userData;
		_launcher = launcher;
		_dialogs = dialogs;
		_keyValueRep = keyValueRep;
		_openSbpUrl = openSbpUrl;
	}

	public async Task<bool> Invoke(bool isSbpSubscriptionEnabled, int carrierId)
	{
		bool result = default;
		object obj;
		int num;
		try
		{
			if (IsBusy)
			{
				result = false;
				return result;
			}
			await ShowBusy("Отправка статуса автоподписки на сервер.\nЖдите...");
			await InvokeImpl(isSbpSubscriptionEnabled, carrierId);
			await HideBusy();
			result = true;
			return result;
		}
		catch (ResponseErrorException ex)
		{
			await HideBusy();
			Log.Error(ex, "Ошибка отправки статуса автоподписки на сервер");
			await _dialogs.ShowError(ex.Message);
			return false;
		}
		catch (Exception ex2)
		{
			obj = ex2;
			num = 2;
		}
		if (num != 2)
		{
			return result;
		}
		Exception ex3 = (Exception)obj;
		await HideBusy();
		Log.Error(ex3, "Ошибка отправки статуса автоподписки на сервер");
		await _dialogs.ShowError("Ошибка отправки статуса автоподписки на сервер");
		return false;
	}

	private async Task InvokeImpl(bool isSbpSubscriptionEnabled, int carrierId)
	{
		IServerClient server = _server;
		DirectPaymentSubscribeOnCarrierRequest directPaymentSubscribeOnCarrierRequest = new DirectPaymentSubscribeOnCarrierRequest
		{
			Subscribe = isSbpSubscriptionEnabled,
			CarrierId = carrierId
		};
		DirectPaymentSubscribeOnCarrierRequest directPaymentSubscribeOnCarrierRequest2 = directPaymentSubscribeOnCarrierRequest;
		directPaymentSubscribeOnCarrierRequest2.PhoneNumber = await _userData.GetVerifiedPhoneNumber();
		DirectPaymentSubscribeOnCarrierRequest directPaymentSubscribeOnCarrierRequest3 = directPaymentSubscribeOnCarrierRequest;
		directPaymentSubscribeOnCarrierRequest3.TariffsFileVersion = await _keyValueRep.GetTariffsVersion();
		directPaymentSubscribeOnCarrierRequest.DeviceTime = _deviceTime.Now();
		DirectPaymentSubscribeOnCarrierResponse directPaymentSubscribeOnCarrierResponse = await server.SubscribeDirectPaymentOnCarrier(directPaymentSubscribeOnCarrierRequest, default);
		if (directPaymentSubscribeOnCarrierResponse.GateUrl != null)
		{
			Log.Debug("Открываем ссылку на автоподписку: " + directPaymentSubscribeOnCarrierResponse.GateUrl);
			await _openSbpUrl.Invoke(directPaymentSubscribeOnCarrierResponse.GateUrl);
		}
	}
}
