namespace TransportMobileClient.Events;

public record SmsReceivedEvent(string Body, string OriginatingAddress, string ServiceCenterAddress) : IEvent;
