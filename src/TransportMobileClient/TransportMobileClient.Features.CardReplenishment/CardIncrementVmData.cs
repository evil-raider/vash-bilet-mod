using TransportMobileClient.Storage;
using TransportMobileClient.ViewModels;

namespace TransportMobileClient.Features.CardReplenishment;

internal record CardIncrementVmData(CardIncrement Increment, TicketVmActionOnConfirmation Action);
