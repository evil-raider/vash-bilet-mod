using System.Threading;
using System.Threading.Tasks;

namespace TransportMobileClient.Services.Workers.CardIncrements;

public interface ICardIncrementsWorkerIteration
{
	CancellationTokenSource ForceNext { get; }

	Task Execute(CancellationToken cancel);

	void RecreateForceNext();
}
