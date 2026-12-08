using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SQLite;

namespace TransportMobileClient.Storage;

public class PassRepository : BaseRepository<Pass>
{
	public PassRepository(SqliteStorage storage)
		: base(storage)
	{
	}

	public static void UpdateAll(SQLiteConnection c, IEnumerable<Pass> passes, IEnumerable<PassRouteLink> links, CancellationToken cancel)
	{
		UpdatePasses(c, passes, cancel);
		UpdatePassRouteLinks(c, links, cancel);
	}

	private static void UpdatePasses(SQLiteConnection c, IEnumerable<Pass> passes, CancellationToken cancel)
	{
		cancel.ThrowIfCancellationRequested();
		c.DeleteAll<Pass>();
		cancel.ThrowIfCancellationRequested();
		if (passes != null)
		{
			c.InsertAll(passes);
		}
	}

	private static void UpdatePassRouteLinks(SQLiteConnection c, IEnumerable<PassRouteLink> links, CancellationToken cancel)
	{
		cancel.ThrowIfCancellationRequested();
		c.DeleteAll<PassRouteLink>();
		cancel.ThrowIfCancellationRequested();
		if (links == null)
		{
			return;
		}
		foreach (PassRouteLink link in links)
		{
			c.InsertOrReplace(link);
		}
	}

	public Task<Pass> ById(int id)
	{
		return Table().FirstOrDefaultAsync((Pass x) => x.Id == id);
	}

	public Task<List<Pass>> ByRoute(int routeId)
	{
		return Db.QueryAsync<Pass>("SELECT * FROM Passes P INNER JOIN PassRouteLinks L ON P.Id=L.PassId WHERE L.RouteId=? ORDER BY P.Priority DESC, P.Id", new object[1] { routeId });
	}

	public Task<List<Route>> AllowedRoutes(int passId)
	{
		return Db.QueryAsync<Route>("SELECT * FROM Routes R INNER JOIN PassRouteLinks L ON R.RouteId=L.RouteId WHERE L.PassId=? ORDER BY Id", new object[1] { passId });
	}

	public Task<List<Pass>> All()
	{
		return (from x in Table()
			orderby x.Priority descending, x.Id
			select x).ToListAsync();
	}
}
