using System.Collections.Generic;
using System.Threading.Tasks;

namespace TransportMobileClient.Storage;

public class CardIncrementRepository : BaseRepository<CardIncrement>
{
	public CardIncrementRepository(SqliteStorage storage)
		: base(storage)
	{
	}

	public Task<CardIncrement> ById(int id)
	{
		return (from x in Table()
			where x.Id == id
			select x).FirstOrDefaultAsync();
	}

	public Task<List<CardIncrement>> ByPhone(string phoneNumber)
	{
		return (from x in Table()
			where x.PhoneNumber == phoneNumber
			orderby x.DateModification descending
			select x).ToListAsync();
	}

	public Task<CardIncrement> WithMaxId(string phoneNumber)
	{
		return (from x in Table()
			where x.PhoneNumber == phoneNumber
			orderby x.Id descending
			select x).FirstOrDefaultAsync();
	}

	public Task<CardIncrement> GetLastCardIncrement(string phoneNumber)
	{
		return (from x in Table()
			where x.PhoneNumber == phoneNumber
			orderby x.Id descending
			select x).FirstOrDefaultAsync();
	}

	public async Task<IReadOnlyList<CardIncrement>> GetProcessingCardIncrements(string phoneNumber)
	{
		return await (from x in Table()
			where x.PhoneNumber == phoneNumber && (int)x.Status != 1 && (int)x.Status != 2
			orderby x.DateModification descending
			select x).ToListAsync();
	}

	public async Task<IReadOnlyList<CardIncrement>> GetProcessedCardIncrements(string phoneNumber)
	{
		return await (from x in Table()
			where x.PhoneNumber == phoneNumber && (int)x.Status == 1
			orderby x.DateAdded descending
			select x).ToListAsync();
	}
}
