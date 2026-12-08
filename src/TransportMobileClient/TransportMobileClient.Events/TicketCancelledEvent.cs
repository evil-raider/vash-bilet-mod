using TransportMobileClient.Storage;

namespace TransportMobileClient.Events;

public record TicketCancelledEvent(Ticket Ticket, string Reason, bool ShouldLogout) : IEvent
{
	public int TicketId => Ticket.Id;
}
