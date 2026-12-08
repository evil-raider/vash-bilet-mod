using System.Collections.Generic;
using System.Threading.Tasks;

namespace TransportMobileClient.ViewModels;

public interface ILoadReplenishmentGroupsInteractor : IInteractorBase
{
	Task<List<ReplenishmentGroup>> Run(bool isFirstTime);
}
