using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SQLite;

namespace TransportMobileClient.Storage;

public class ActivePassRepository : BaseRepository<ActivePass>
{
	public ActivePassRepository(SqliteStorage storage)
		: base(storage)
	{
	}

	public Task UpdateAll(IEnumerable<ActivePass> passes, CancellationToken cancel)
	{
		return Db.RunInTransactionAsync((SQLiteConnection c) =>
		{
			cancel.ThrowIfCancellationRequested();
			c.DeleteAll<ActivePass>();
			cancel.ThrowIfCancellationRequested();
			if (passes != null)
			{
				c.InsertAll(passes);
			}
		});
	}

	public Task<List<ActivePass>> ByPhone(string phoneNumber)
	{
		return (from x in Table()
			where x.PhoneNumber == phoneNumber
			orderby x.LastStatusDateTime
			select x).ToListAsync();
	}

	public Task<int> Count(string phoneNumber)
	{
		return Table().CountAsync((ActivePass x) => x.PhoneNumber == phoneNumber);
	}

	public async Task<ActivePass> GetOverlappingPassOrNull(DateTimeOffset startDate, DateTimeOffset endDate)
	{
		return await Table().FirstOrDefaultAsync((ActivePass x) => x.EndDateTime != null && x.DateAdded < endDate && x.EndDateTime > startDate);
	}
}
