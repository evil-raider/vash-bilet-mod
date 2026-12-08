using System;
using System.Threading.Tasks;
using TransportMobileClient.Storage;

namespace TransportMobileClient.ViewModels.Main;

public interface IMainBuyPassInteractor : IInteractorBase
{
	Task Run(RouteState routeState, Pass passForBuying, TicketVmActionOnConfirmation onConfirmationAction, DateTimeOffset? expectedTicketStartDateTime, int customRegionId = 0);
}
