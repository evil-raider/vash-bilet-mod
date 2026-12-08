using System;

namespace TransportMobileClient.Utils;

public interface IMyTimer : IDisposable
{
	void ExecuteAfter(TimeSpan after);

	void ExecuteEvery(TimeSpan period, TimeSpan? firstDelay = null);

	void Stop();
}
