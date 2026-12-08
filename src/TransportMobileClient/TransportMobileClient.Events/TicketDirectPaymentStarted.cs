namespace TransportMobileClient.Events;

public record TicketDirectPaymentStarted(int TicketId) : IEvent;
