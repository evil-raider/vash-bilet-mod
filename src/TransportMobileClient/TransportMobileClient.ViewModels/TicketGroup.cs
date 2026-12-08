using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace TransportMobileClient.ViewModels;

public class TicketGroup : ObservableCollection<TicketRow>
{
	public string DateHeader { get; }

	public TicketGroup(string dateHeader, IEnumerable<TicketRow> rows)
		: base(rows)
	{
		DateHeader = dateHeader;
	}
}
