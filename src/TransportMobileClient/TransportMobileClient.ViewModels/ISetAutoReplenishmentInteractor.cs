using System.Threading.Tasks;

namespace TransportMobileClient.ViewModels;

public interface ISetAutoReplenishmentInteractor : IInteractorBase
{
	Task Run(bool isAutoReplenishmentEnabled);
}
