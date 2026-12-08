using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace TransportMobileClient.ViewModels;

public interface ILoadPassesForBuyingInteractor : IInteractorBase
{
	Task<List<PassForBuyingRow>> Run(Func<PassForBuyingRow, Task> onBuyPass);
}
