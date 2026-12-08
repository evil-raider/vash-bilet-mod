using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NLog;
using Server.Client;
using Server.Client.Models;
using TransportMobileClient.Storage;
using TransportMobileClient.Utils;
using TransportMobileClient.ViewModels;

namespace TransportMobileClient.Features.Registration;

public class RegistrationInteractor : IRegistrationInteractor
{
	private static readonly ILogger Log = Logs.Get<RegistrationInteractor>();

	private readonly IAppDialogService _dialogs;

	private readonly IUserDataStorage _userDataStorage;

	private readonly IServerClient _server;

	public RegistrationInteractor(IAppDialogService dialogs, IUserDataStorage userDataStorage, IServerClient server)
	{
		_dialogs = dialogs;
		_userDataStorage = userDataStorage;
		_server = server;
	}

	public async Task ShowSuccessfulRegistrationMessage(bool oldLitepassUser, int reRegisterTimes)
	{
		if (oldLitepassUser)
		{
			await _dialogs.ShowInfo("Добро пожаловать в Ваш Билет - удобное и простое приложение для оплаты проезда Вашим смартфоном. Для Вас создан новый электронный кошелек, обслуживаемый НКО Моби.Деньги. Оплачивайте проезд везде, где принимают Ваш Билет.");
		}
		else if (reRegisterTimes == 0)
		{
			await _dialogs.ShowInfo("Добро пожаловать в Ваш Билет - удобное и простое приложение для оплаты проезда Вашим смартфоном. Пополните Ваш счет при помощи банковской карты любого банка и оплачивайте проезд везде, где принимают Ваш Билет");
		}
		else
		{
			await _dialogs.ShowInfo("Добро пожаловать в Ваш Билет - удобное и простое приложение для оплаты проезда Вашим смартфоном. Ваш счет восстановлен и перенесен на это устройство. Оплачивайте проезд везде, где принимают Ваш Билет");
		}
	}

	public async Task TryChooseRegion(string phoneNumber)
	{
		_ = 2;
		try
		{
			GetRegionsListResponse rs = await _server.GetRegionList(new BaseDeviceRequest
			{
				PhoneNumber = phoneNumber,
				TariffsFileVersion = -1,
				DeviceTime = DateTimeOffset.Now
			}, default);
			RegionVM selected = await _dialogs.ShowRegionSelection(ToRegionVM(rs.Regions), canCancel: false);
			if (selected != null)
			{
				RegionDTO regionDTO = rs.Regions.FirstOrDefault((RegionDTO x) => x.Code == selected.Id);
				if (regionDTO == null)
				{
					Log.Error("Не удалось подорбать регион из списка после выбора региона в далоге");
				}
				else
				{
					await SaveRegionInfo(regionDTO);
				}
			}
		}
		catch (Exception exception)
		{
			Log.Error(exception, "Ошибка выбора региона");
		}
	}

	private List<RegionVM> ToRegionVM(RegionDTO[] regions)
	{
		return regions.Select((RegionDTO x) => new RegionVM(x.Code, RegionMap.GetNameById(x.Code))).ToList();
	}

	private async Task SaveRegionInfo(RegionDTO region)
	{
		await _userDataStorage.SaveRegionId(region.Code);
		await _userDataStorage.SaveBankCommission(region.BankCardComissionAmount);
	}
}
