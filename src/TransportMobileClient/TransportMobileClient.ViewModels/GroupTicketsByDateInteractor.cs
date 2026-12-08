using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using TransportMobileClient.Storage;
using TransportMobileClient.Utils;

namespace TransportMobileClient.ViewModels;

public class GroupTicketsByDateInteractor : InteractorBase, IGroupTicketsByDateInteractor, IInteractorBase
{
	private readonly IDeviceTime _deviceTime;

	private readonly SqliteRepository _rep;

	public GroupTicketsByDateInteractor(IDeviceTime deviceTime, SqliteRepository rep)
	{
		_deviceTime = deviceTime;
		_rep = rep;
	}

	public Task<List<TicketGroup>> Run(string phone)
	{
		return Task.Run(() => RunInBackground(phone));
	}

	private async Task<List<TicketGroup>> RunInBackground(string phone)
	{
		return GroupByDate(await _rep.Tickets.GetTicketsByPhone(phone));
	}

	private List<TicketGroup> GroupByDate(List<Ticket> tickets)
	{
		DateTimeOffset now = _deviceTime.Now();
		IEnumerable<IGrouping<DateTime, TicketRow>> enumerable = from t in tickets
			select new TicketRow(t, _deviceTime) into t
			group t by t.DateStart.Date;
		List<TicketGroup> list = new List<TicketGroup>();
		foreach (IGrouping<DateTime, TicketRow> item in enumerable)
		{
			string groupHeader = GetGroupHeader(item.Key, now);
			list.Add(new TicketGroup(groupHeader, new ObservableCollection<TicketRow>(item)));
		}
		return list;
	}

	private static string GetGroupHeader(DateTime groupDate, DateTimeOffset now)
	{
		if (!(groupDate == now.Date))
		{
			if (!(groupDate == now.Date.AddDays(-1.0)))
			{
				return groupDate.ToString("dd.MM.yyyy");
			}
			return "ВЧЕРА";
		}
		return "СЕГОДНЯ";
	}
}
