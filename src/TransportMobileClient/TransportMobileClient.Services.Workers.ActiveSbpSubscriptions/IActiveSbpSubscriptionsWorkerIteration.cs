using System.Threading;
using System.Threading.Tasks;

namespace TransportMobileClient.Services.Workers.ActiveSbpSubscriptions;

public interface IActiveSbpSubscriptionsWorkerIteration
{
	CancellationTokenSource ForceNext { get; }

	Task Execute(CancellationToken cancel);

	void RecreateForceNext();
}
