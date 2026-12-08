using System;
using System.Threading.Tasks;
using TransportMobileClient.Storage;

namespace TransportMobileClient.ViewModels;

public interface IGetActivePassWithOverlappingDatesInteractor : IInteractorBase
{
	Task<ActivePass> Run(DateTimeOffset rowStartDate, DateTimeOffset? rowEndDate);
}
