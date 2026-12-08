namespace TransportMobileClient.Events;

public record TicketConfirmedEvent(int TicketId) : IEvent;
