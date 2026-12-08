using System;
using System.Threading;
using System.Threading.Tasks;

namespace TransportMobileClient.Utils;

internal class Tasking : ITasking
{
	public Task Delay(TimeSpan delay, CancellationToken cancel)
	{
		return Task.Delay(delay, cancel);
	}
}
