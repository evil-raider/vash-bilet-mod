using System.Threading.Tasks;
using TransportMobileClient.Storage;

namespace TransportMobileClient.ViewModels;

public class SaveSelectedRouteRegionIdIfNew
{
	private readonly IUserDataStorage _userData;

	private readonly IAppDialogService _dialogs;

	public SaveSelectedRouteRegionIdIfNew(IUserDataStorage userData, IAppDialogService dialogs)
	{
		_userData = userData;
		_dialogs = dialogs;
	}

	public async Task Run(int selectedRouteRegionId)
	{
		if (await _userData.GetRegionId() != selectedRouteRegionId)
		{
			await _userData.SaveRegionId(selectedRouteRegionId);
			RegionVM regionVM = new RegionVM(selectedRouteRegionId, RegionMap.GetNameById(selectedRouteRegionId));
			await _dialogs.ShowInfo("Ваш регион изменён на\n" + regionVM.DisplayText + "\n\nПриятных поездок!");
		}
	}
}
