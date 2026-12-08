using System.Threading;
using System.Threading.Tasks;

namespace TransportMobileClient.Services.Workers.ActivePasses;

public interface IActivePassesWorkerIteration
{
	CancellationTokenSource ForceNext { get; }

	Task Execute(CancellationToken cancel);

	void RecreateForceNext();
}
