using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SQLite;

namespace TransportMobileClient.Storage;

public class ActiveSbpSubscriptionRepository : BaseRepository<ActiveSbpSubscription>
{
	public ActiveSbpSubscriptionRepository(SqliteStorage storage)
		: base(storage)
	{
	}

	public Task UpdateAll(IEnumerable<ActiveSbpSubscription> subscriptions, CancellationToken cancel)
	{
		return Db.RunInTransactionAsync((SQLiteConnection c) =>
		{
			cancel.ThrowIfCancellationRequested();
			c.DeleteAll<ActiveSbpSubscription>();
			cancel.ThrowIfCancellationRequested();
			if (subscriptions != null)
			{
				c.InsertAll(subscriptions);
			}
		});
	}

	public async Task<bool> HasSubscription(string phoneNumber, int carrierId)
	{
		return await Table().FirstOrDefaultAsync((ActiveSbpSubscription x) => x.PhoneNumber == phoneNumber && x.CarrierId == carrierId) != null;
	}

	public Task<int> Count(string phoneNumber)
	{
		return Table().CountAsync((ActiveSbpSubscription x) => x.PhoneNumber == phoneNumber);
	}
}
