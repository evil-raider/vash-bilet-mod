using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NLog;
using TransportMobileClient.Storage;
using TransportMobileClient.Utils;

namespace TransportMobileClient.ViewModels;

public class LoadRegionsInteractor
{
	private static readonly ILogger Log = Logs.Get<LoadRegionsInteractor>();

	private readonly SqliteRepository _rep;

	private readonly IUserDataStorage _userData;

	public LoadRegionsInteractor(SqliteRepository rep, IUserDataStorage userData)
	{
		_rep = rep;
		_userData = userData;
	}

	public async Task<LoadRegionsResult> Run()
	{
		List<RegionVM> regions = await LoadRegions();
		return new LoadRegionsResult(regions, await GetSelectedRegionFromSettings(regions));
	}

	private async Task<List<RegionVM>> LoadRegions()
	{
		return (await _rep.Routes.GetRegionIds()).Select((int id) => new RegionVM(id, RegionMap.GetNameById(id))).ToList();
	}

	private async Task<RegionVM> GetSelectedRegionFromSettings(IEnumerable<RegionVM> regions)
	{
		int regionId = await _userData.GetRegionId();
		if (regionId <= 0)
		{
			return null;
		}
		RegionVM regionVM = regions.FirstOrDefault((RegionVM x) => x.Id == regionId);
		if (regionVM == null)
		{
			Log.Warn($"Сохраненный ранее регион не найден среди всех доступных: RegionId={regionId}");
		}
		return regionVM;
	}
}
