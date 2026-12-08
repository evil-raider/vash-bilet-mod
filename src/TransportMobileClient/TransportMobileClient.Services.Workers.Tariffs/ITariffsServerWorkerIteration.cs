using System.Threading;
using System.Threading.Tasks;

namespace TransportMobileClient.Services.Workers.Tariffs;

public interface ITariffsServerWorkerIteration
{
	Task Execute(CancellationToken cancel);
}
