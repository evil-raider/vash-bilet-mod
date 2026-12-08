using System;
using System.Threading.Tasks;
using Prism.Navigation;
using TransportMobileClient.Storage;

namespace TransportMobileClient.ViewModels.Main;

public class MainSelectRouteManuallyInteractor : InteractorBase
{
	private readonly SqliteRepository _rep;

	private readonly IAppDialogService _dialogs;

	private readonly INavigationService _navigation;

	public event Func<Task> ShowNoTariffsErrorRequested;

	public MainSelectRouteManuallyInteractor(SqliteRepository rep, IAppDialogService dialogs, INavigationService navigation)
	{
		_rep = rep;
		_dialogs = dialogs;
		_navigation = navigation;
	}

	public async Task Run()
	{
		if (IsBusy)
		{
			return;
		}
		try
		{
			IsBusy = true;
			if (await _rep.KeyValues.GetTariffsVersion() < 14)
			{
				if (ShowNoTariffsErrorRequested != null)
				{
					await ShowNoTariffsErrorRequested();
				}
			}
			else
			{
				await _dialogs.ShowInfo("Вы можете выбрать маршрут из списка в ручном режиме, если не читается (поврежден) QR-код в салоне. Убедитесь, что перевозчик принимает оплату Ваш Билет.");
				await _navigation.ShowRouteManualSelection();
			}
		}
		finally
		{
			IsBusy = false;
		}
	}
}
