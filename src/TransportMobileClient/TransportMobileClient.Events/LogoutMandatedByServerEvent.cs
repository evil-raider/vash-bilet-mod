namespace TransportMobileClient.Events;

public record LogoutMandatedByServerEvent(string Reason) : IEvent;
