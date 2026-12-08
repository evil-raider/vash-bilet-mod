using System.Threading.Tasks;

namespace TransportMobileClient.ViewModels.Main;

public interface ISendSbpSubscriptionToServerInteractor : IInteractorBase
{
	Task<bool> Invoke(bool isSbpSubscriptionEnabled, int routeCarrierId);
}
