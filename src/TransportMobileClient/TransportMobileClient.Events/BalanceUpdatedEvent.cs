namespace TransportMobileClient.Events;

public record BalanceUpdatedEvent(decimal Value, decimal IncrementSum, bool IsAutoreplanishment, bool IsAutoreplanishmentEnabled, bool IsInitialBalanceUpdate) : IEvent;
