using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SQLite;

namespace TransportMobileClient.Storage;

public class TicketRepository : BaseRepository<Ticket>
{
	public TicketRepository(SqliteStorage storage)
		: base(storage)
	{
	}

	public async Task AddNew(Ticket newTicket)
	{
		if (!newTicket.ActivePassId.HasValue)
		{
			await Add(newTicket);
			return;
		}
		await Db.RunInTransactionAsync((SQLiteConnection c) =>
		{
			c.Insert(newTicket);
			c.Execute("UPDATE ActivePasses SET RemainingTravelCount = RemainingTravelCount - 1 WHERE Id = ? AND RemainingTravelCount IS NOT NULL", newTicket.ActivePassId);
		});
	}

	public async Task Cancel(Ticket ticket)
	{
		ticket.State = 3;
		if (!ticket.ActivePassId.HasValue)
		{
			await Update(ticket);
			return;
		}
		await Db.RunInTransactionAsync((SQLiteConnection c) =>
		{
			c.Update(ticket);
			c.Execute("UPDATE ActivePasses SET RemainingTravelCount = RemainingTravelCount + 1 WHERE Id = ? AND RemainingTravelCount IS NOT NULL", ticket.ActivePassId);
		});
	}

	public Task<List<Ticket>> GetTicketsByPhone(string phoneNumber)
	{
		return (from x in Table()
			where (x.PhoneNumber == phoneNumber && x.PassId == (int?)null) || (x.PassId != (int?)null && x.ActivePassId != (int?)null)
			orderby x.Id descending
			select x).ToListAsync();
	}

	public Task<List<Ticket>> GetPassBuyingsByPhone(string phoneNumber)
	{
		return (from x in Table()
			where x.PhoneNumber == phoneNumber && x.PassId != (int?)null && x.ActivePassId == (int?)null
			orderby x.Id descending
			select x).ToListAsync();
	}

	public Task<Ticket> GetLastPassBuying(string phoneNumber)
	{
		return (from x in Table()
			where x.PhoneNumber == phoneNumber && x.PassId != (int?)null && x.ActivePassId == (int?)null
			orderby x.Id descending
			select x).FirstOrDefaultAsync();
	}

	public Task<Ticket> ById(int id)
	{
		return (from x in Table()
			where x.Id == id
			select x).FirstOrDefaultAsync();
	}

	public Task<Ticket> ByOrderNumber(int orderNumber)
	{
		return (from x in Table()
			where x.OrderNumber == orderNumber
			select x).FirstOrDefaultAsync();
	}

	public Task<Ticket> GetLastTicket(string phoneNumber)
	{
		return (from x in Table()
			where x.PhoneNumber == phoneNumber && x.State != 3
			orderby x.Id descending
			select x).FirstOrDefaultAsync();
	}

	public async Task<LastTicketForUI> GetLastTicketForUI(string phoneNumber, DateTimeOffset maxDate)
	{
		LastTicketForUI result = null;
		await Db.RunInTransactionAsync((SQLiteConnection c) =>
		{
			Ticket uiTicket = (from x in c.Table<Ticket>()
				where x.DateStart > maxDate
				where x.PhoneNumber == phoneNumber && x.State != 3 && (x.PassId == (int?)null || (x.PassId != (int?)null && x.ActivePassId != (int?)null))
				orderby x.Id descending
				select x).FirstOrDefault();
			int ticketsCount = (from x in c.Table<Ticket>()
				where x.DateStart > maxDate
				where x.PhoneNumber == phoneNumber && x.State != 3 && (x.PassId == (int?)null || (x.PassId != (int?)null && x.ActivePassId != (int?)null))
				select x).Count();
			Ticket ticket = (from x in c.Table<Ticket>()
				where x.PhoneNumber == phoneNumber && x.State != 3
				orderby x.Id descending
				select x).FirstOrDefault();
			result = new LastTicketForUI(uiTicket, ticket, ticketsCount);
		});
		return result;
	}

	public Task<Ticket[]> GetUnsentTickets()
	{
		return (from x in Table()
			where x.State == 0 || x.State == 2
			orderby x.Id
			select x).ToArrayAsync();
	}

	public Task<decimal> GetNegativeBalance(string phoneNumber, DateTimeOffset actualizationDate)
	{
		return Db.ExecuteScalarAsync<decimal>("SELECT ifnull(SUM(Price), 0) FROM Tickets WHERE PhoneNumber = ? AND ActivePassId IS NULL AND IsDirectPayment != 1 AND ((State = ? AND ServerTime > ?) OR State = ? OR State = ?)", new object[5] { phoneNumber, 1, actualizationDate, 0, 2 });
	}

	public Task<decimal> GetNegativeConfirmedBalance(string phoneNumber, DateTimeOffset serverDateStart, DateTimeOffset serverDateEnd)
	{
		return Db.ExecuteScalarAsync<decimal>("SELECT ifnull(SUM(Price), 0) FROM Tickets WHERE PhoneNumber = ? AND State = ? AND ServerTime > ? AND ServerTime < ?", new object[4] { phoneNumber, 1, serverDateStart, serverDateEnd });
	}

	public async Task<bool> UpdateTicketAsCancellationRequested(int id)
	{
		return await Db.ExecuteAsync("UPDATE Tickets SET State = ? WHERE Id = ? AND State = ?", 2, id, 0) > 0;
	}

	public async Task CreateDemoTickets(string phoneNumber)
	{
		await DeleteAll();
		DateTimeOffset now = DateTimeOffset.Now;
		int i = 49;
		while (i >= 0)
		{
			DateTimeOffset dateStart = i switch
			{
				1 => now.AddMinutes(-30.0), 
				0 => now, 
				_ => now.AddHours(-i * 6), 
			};
			Ticket entity = new Ticket
			{
				RegionId = i,
				CarrierId = i,
				RouteId = i,
				TransactionId = Guid.NewGuid(),
				RouteName = "№303A Автовокзал - с. Пионерское",
				PhoneNumber = phoneNumber,
				SerialNumber = "9161131427-03",
				OrderNumber = i + 1,
				OrganizationName = "МУП \"Липецкие автобусные линии\" г.Липецк",
				DateStart = dateStart,
				Price = 100 + i,
				StartBusStop = "Автовокзал",
				EndBusStop = "с. Пионерское",
				VehicleId = "У787НА48",
				WalletNumber = "123456789"
			};
			await Add(entity);
			int num = i - 1;
			i = num;
		}
	}

	public async Task<List<Ticket>> GetRecentTicketsPayedWithPass(string phone, DateTimeOffset maxDate)
	{
		List<Ticket> result = null;
		await Db.RunInTransactionAsync((SQLiteConnection c) =>
		{
			result = (from x in c.Table<Ticket>()
				where x.DateStart > maxDate && x.PhoneNumber == phone && x.State != 3 && x.PassId != (int?)null && x.ActivePassId != (int?)null
				orderby x.Id descending
				select x).ToList();
		});
		return result;
	}
}
