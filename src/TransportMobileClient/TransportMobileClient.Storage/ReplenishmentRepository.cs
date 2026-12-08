using System.Collections.Generic;
using System.Threading.Tasks;

namespace TransportMobileClient.Storage;

public class ReplenishmentRepository : BaseRepository<Replenishment>
{
	public ReplenishmentRepository(SqliteStorage storage)
		: base(storage)
	{
	}

	public Task<List<Replenishment>> ByPhone(string phoneNumber)
	{
		return (from x in Table()
			where x.PhoneNumber == phoneNumber
			orderby x.LastStatusDateTime descending
			select x).ToListAsync();
	}

	public Task<Replenishment> WithMaxId(string phoneNumber)
	{
		return (from x in Table()
			where x.PhoneNumber == phoneNumber
			orderby x.Id descending
			select x).FirstOrDefaultAsync();
	}
}
