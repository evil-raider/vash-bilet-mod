using System.Threading;
using System.Threading.Tasks;
using TransportMobileClient.Storage;

namespace TransportMobileClient.Services.Workers.ActivePasses;

public interface IActivePassesWorkerCache
{
	Task Update(ActivePass[] actualPasses, string phoneNumber, CancellationToken cancel);
}
