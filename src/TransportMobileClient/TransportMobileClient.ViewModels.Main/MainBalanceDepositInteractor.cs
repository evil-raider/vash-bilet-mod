using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Threading.Tasks;
using NLog;
using Prism.Navigation;
using Server.Client;
using Server.Client.Models;
using TransportMobileClient.Storage;
using TransportMobileClient.Utils;

namespace TransportMobileClient.ViewModels.Main;

public class MainBalanceDepositInteractor : InteractorBase
{
	private static readonly ILogger Log = Logs.Get<MainBalanceDepositInteractor>();

	private readonly SqliteRepository _rep;

	private readonly INavigationService _navigation;

	private readonly IUserDataStorage _userData;

	private readonly IAppDialogService _dialogs;

	private readonly IServerClient _server;

	public MainBalanceDepositInteractor(SqliteRepository rep, INavigationService navigation, IUserDataStorage userData, IAppDialogService dialogs, IServerClient server)
	{
		_rep = rep;
		_navigation = navigation;
		_userData = userData;
		_dialogs = dialogs;
		_server = server;
	}

	public async Task Invoke()
	{
		if (IsBusy)
		{
			return;
		}
		try
		{
			int regionId = await _userData.GetRegionId();
			decimal? num = await _userData.GetBankCommission();
			if (regionId <= 0)
			{
				await ChooseRegionAndShowDeposit();
			}
			else if (num.HasValue)
			{
				await ShowDeposit(regionId, num.Value);
			}
			else
			{
				await GetBankCommissionFromServerAndShowDeposit(regionId);
			}
		}
		catch (ResponseErrorException ex)
		{
			Log.Error(ex, "Ошибка открытия диалога пополнения");
			await _dialogs.ShowError(ex.ErrorDescription);
		}
		catch (Exception exception)
		{
			Log.Error(exception, "Ошибка открытия диалога пополнения");
			await _dialogs.ShowError("Нет связи с сервером");
		}
	}

	private async Task ChooseRegionAndShowDeposit()
	{
		RegionDTO[] regions = await LoadRegionsFromServer();
		RegionVM selected = await _dialogs.ShowRegionSelection(ToRegionsVM(regions));
		if (selected != null)
		{
			RegionDTO region = regions.FirstOrDefault((RegionDTO x) => x.Code == selected.Id);
			if (region == null)
			{
				Log.Error("Не удалось подорбать регион из списка после выбора региона в далоге");
				return;
			}
			await SaveRegionInfo(region);
			await ShowDeposit(region.Code, region.BankCardComissionAmount);
		}
	}

	private async Task GetBankCommissionFromServerAndShowDeposit(int regionId)
	{
		RegionDTO[] regions = await LoadRegionsFromServer();
		RegionDTO region = regions.FirstOrDefault((RegionDTO x) => x.Code == regionId);
		if (region == null)
		{
			RegionVM selected = await _dialogs.ShowRegionSelection(ToRegionsVM(regions));
			if (selected == null)
			{
				return;
			}
			region = regions.FirstOrDefault((RegionDTO x) => x.Code == selected.Id);
			if (region == null)
			{
				Log.Error("Не удалось подорбать регион из списка после выбора региона в диалоге");
				return;
			}
		}
		await SaveRegionInfo(region);
		await ShowDeposit(region.Code, region.BankCardComissionAmount);
	}

	private async Task<RegionDTO[]> LoadRegionsFromServer()
	{
		await ShowBusy("Загрузка данных с сервера");
		Exception obj = null;
		int num = 0;
		RegionDTO[] regions = default;
		try
		{
			string phoneNumber = await _userData.GetVerifiedPhoneNumber();
			int tariffsFileVersion = await _rep.KeyValues.GetTariffsVersion();
			regions = (await _server.GetRegionList(new BaseDeviceRequest
			{
				PhoneNumber = phoneNumber,
				DeviceTime = DateTimeOffset.Now,
				TariffsFileVersion = tariffsFileVersion
			}, default)).Regions;
			num = 1;
		}
		catch (Exception obj2)
		{
			obj = obj2;
		}
		await HideBusy();
		Exception obj3 = obj;
		if (obj3 != null)
		{
			ExceptionDispatchInfo.Capture(obj3).Throw();
		}
		if (num == 1)
		{
			return regions;
		}
		RegionDTO[] result = default;
		return result;
	}

	private static List<RegionVM> ToRegionsVM(RegionDTO[] regions)
	{
		return regions.Select((RegionDTO x) => new RegionVM(x.Code, RegionMap.GetNameById(x.Code))).ToList();
	}

	private async Task SaveRegionInfo(RegionDTO region)
	{
		await _userData.SaveRegionId(region.Code);
		await _userData.SaveBankCommission(region.BankCardComissionAmount);
	}

	private Task ShowDeposit(int regionCode, decimal commission)
	{
		return RunBusy(() => _navigation.ShowDeposit(regionCode, commission), (Exception ex) =>
		{
			Log.Error(ex, "Ошибка открытия экрана пополнения");
		});
	}
}
