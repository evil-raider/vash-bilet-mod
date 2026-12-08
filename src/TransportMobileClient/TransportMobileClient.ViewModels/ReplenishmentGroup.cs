using System.Collections.Generic;

namespace TransportMobileClient.ViewModels;

public class ReplenishmentGroup : List<ReplenishmentRow>
{
	public string DateHeader { get; }

	public ReplenishmentGroup(string dateHeader, IEnumerable<ReplenishmentRow> rows)
		: base(rows)
	{
		DateHeader = dateHeader;
	}
}
