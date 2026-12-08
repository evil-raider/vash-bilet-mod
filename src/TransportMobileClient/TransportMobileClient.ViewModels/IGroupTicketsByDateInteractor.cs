using System.Collections.Generic;
using System.Threading.Tasks;

namespace TransportMobileClient.ViewModels;

public interface IGroupTicketsByDateInteractor : IInteractorBase
{
	Task<List<TicketGroup>> Run(string phone);
}
