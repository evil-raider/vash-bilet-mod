using System;
using System.Threading;
using System.Threading.Tasks;

namespace TransportMobileClient.Utils;

public interface ITasking
{
	Task Delay(TimeSpan delay, CancellationToken cancel);
}
