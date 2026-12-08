using System.Collections.Generic;
using System.Threading.Tasks;

namespace TransportMobileClient.ViewModels;

public interface ILoadActivePassesInteractor : IInteractorBase
{
	Task<List<ActivePassRow>> Run();

	Task<List<ActivePassRow>> Run(int routeId);
}
