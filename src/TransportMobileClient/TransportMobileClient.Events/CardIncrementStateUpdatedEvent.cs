using TransportMobileClient.Storage;

namespace TransportMobileClient.Events;

public record CardIncrementStateUpdatedEvent(CardIncrement Operation) : IEvent;
