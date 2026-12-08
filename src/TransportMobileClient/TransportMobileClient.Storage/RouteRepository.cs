using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SQLite;
using TransportMobileClient.Storage.Zones;
using TransportMobileClient.Utils;

namespace TransportMobileClient.Storage;

public class RouteRepository : BaseRepository<Route>
{
	private readonly Version _appVersion;

	public RouteRepository(SqliteStorage storage, Version appVersion)
		: base(storage)
	{
		_appVersion = appVersion;
	}

	public async Task<Route> Get(RouteIdentity rid)
	{
		Route route = await (from r in Table()
			where r.CarrierId == rid.CarrierId && r.RouteId == rid.RouteId
			select r).FirstOrDefaultAsync();
		return route.IsSupported(_appVersion) ? route : null;
	}

	public async Task<IEnumerable<Route>> GetRoutesForManualSelection(int regionId)
	{
		return (await (from x in (regionId > 0) ? (from x in Table()
				where x.Number != (int?)null && x.ParentRouteId == (int?)null && x.RegionId == regionId
				select x) : (from x in Table()
				where x.Number != (int?)null && x.ParentRouteId == (int?)null
				select x)
			orderby x.Number, x.Letter
			select x).ToArrayAsync()).FilterSupported(_appVersion);
	}

	public async Task<IEnumerable<Route>> GetSubRoutesForManualSelection(RouteIdentity rid)
	{
		return (await (from x in Table()
			where x.CarrierId == rid.CarrierId && x.ParentRouteId == (int?)rid.RouteId && x.Number != (int?)null
			orderby x.Number, x.Letter
			select x).ToArrayAsync()).FilterSupported(_appVersion);
	}

	public async Task<List<ZoneStop>> GetInStops(RouteIdentity rid)
	{
		Route route = await Table().FirstOrDefaultAsync((Route r) => r.CarrierId == rid.CarrierId && r.RouteId == rid.RouteId && r.ZoneInfo != null);
		if (route == null)
		{
			return new List<ZoneStop>();
		}
		return ZoneTariffsSerializer.Deserialize(route.ZoneInfo).Stops;
	}

	public async Task<List<ZoneOutStop>> GetOutStops(RouteIdentity rid, int inStopNumber)
	{
		Route route = await Table().FirstOrDefaultAsync((Route r) => r.CarrierId == rid.CarrierId && r.RouteId == rid.RouteId && r.ZoneInfo != null);
		if (route == null)
		{
			return new List<ZoneOutStop>();
		}
		ZoneTariffs zoneTariffs = ZoneTariffsSerializer.Deserialize(route.ZoneInfo);
		Dictionary<int, ZoneStop> dictionary = zoneTariffs.Stops.ToDictionary((ZoneStop x) => x.Number);
		List<ZoneOutStop> list = new List<ZoneOutStop>();
		if (zoneTariffs.Backward.TryGetTariffByStopNumber(inStopNumber, out var stopTariff))
		{
			foreach (ZoneRidePrice item in stopTariff.RidePrices.AsEnumerable().Reverse())
			{
				list.Add(new ZoneOutStop(dictionary[item.StopNumber], item.Price.KopeksToRubs(), IsForwardDirection: false));
			}
		}
		list.Add(new ZoneOutStop(dictionary[inStopNumber], 0m, IsForwardDirection: false));
		if (zoneTariffs.Forward.TryGetTariffByStopNumber(inStopNumber, out var stopTariff2))
		{
			foreach (ZoneRidePrice ridePrice in stopTariff2.RidePrices)
			{
				list.Add(new ZoneOutStop(dictionary[ridePrice.StopNumber], ridePrice.Price.KopeksToRubs(), IsForwardDirection: true));
			}
		}
		return list;
	}

	public async Task<bool> HasEwalletCarrier(int regionId)
	{
		return await ((regionId > 0) ? Table().FirstOrDefaultAsync((Route x) => !x.PayBySbp && x.RegionId == regionId) : Table().FirstOrDefaultAsync((Route x) => !x.PayBySbp)) != null;
	}

	public Task<List<int>> GetRegionIds()
	{
		return Db.QueryScalarsAsync<int>("SELECT DISTINCT RegionId FROM Routes ORDER BY RegionId", Array.Empty<object>());
	}

	public static void UpdateAll(SQLiteConnection c, IEnumerable<Route> routes, CancellationToken cancel)
	{
		cancel.ThrowIfCancellationRequested();
		c.DeleteAll<Route>();
		cancel.ThrowIfCancellationRequested();
		if (routes != null)
		{
			c.InsertAll(routes);
		}
	}
}
