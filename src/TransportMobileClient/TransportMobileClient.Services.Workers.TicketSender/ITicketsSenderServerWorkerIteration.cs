using System.Threading;
using System.Threading.Tasks;

namespace TransportMobileClient.Services.Workers.TicketSender;

public interface ITicketsSenderServerWorkerIteration
{
	CancellationTokenSource ForceNext { get; }

	Task Execute(CancellationToken cancel);

	void RecreateForceNext();
}
