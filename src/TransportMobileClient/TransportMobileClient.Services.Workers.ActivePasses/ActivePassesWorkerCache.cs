using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TransportMobileClient.Storage;

namespace TransportMobileClient.Services.Workers.ActivePasses;

internal class ActivePassesWorkerCache : IActivePassesWorkerCache
{
	private readonly SqliteRepository _rep;

	public ActivePassesWorkerCache(SqliteRepository rep)
	{
		_rep = rep;
	}

	public async Task Update(ActivePass[] actualPasses, string phoneNumber, CancellationToken cancel)
	{
		UpdateActualPassesFromOldPasses(actualPasses, await GetOldActivePassesMap(phoneNumber, cancel));
		await SaveActualPasses(actualPasses, cancel);
	}

	private async Task<Dictionary<int, ActivePass>> GetOldActivePassesMap(string phoneNumber, CancellationToken cancel)
	{
		Dictionary<int, ActivePass> result = (await _rep.ActivePasses.ByPhone(phoneNumber)).ToDictionary((ActivePass x) => x.Id);
		cancel.ThrowIfCancellationRequested();
		return result;
	}

	private static void UpdateActualPassesFromOldPasses(IEnumerable<ActivePass> actualPasses, IReadOnlyDictionary<int, ActivePass> oldPassesMap)
	{
		if (oldPassesMap.Count == 0)
		{
			return;
		}
		foreach (ActivePass actualPass in actualPasses)
		{
			ActivePass valueOrDefault = oldPassesMap.GetValueOrDefault(actualPass.Id);
			if (!(valueOrDefault == null) && valueOrDefault.RemainingTravelCount.HasValue && actualPass.RemainingTravelCount.HasValue)
			{
				actualPass.RemainingTravelCount = Math.Min(valueOrDefault.RemainingTravelCount.Value, actualPass.RemainingTravelCount.Value);
			}
		}
	}

	private Task SaveActualPasses(IEnumerable<ActivePass> actualPasses, CancellationToken cancel)
	{
		return _rep.ActivePasses.UpdateAll(actualPasses, cancel);
	}
}
