using System;
using System.Threading;

namespace TransportMobileClient.Utils;

internal class MyTimer : IMyTimer, IDisposable
{
	private readonly Timer _timer;

	public MyTimer(Action callback)
	{
		_timer = new Timer((object _) =>
		{
			callback();
		});
	}

	public void ExecuteAfter(TimeSpan after)
	{
		_timer.Change(after, Timeout.InfiniteTimeSpan);
	}

	public void ExecuteEvery(TimeSpan period, TimeSpan? firstDelay)
	{
		TimeSpan dueTime = firstDelay ?? period;
		_timer.Change(dueTime, period);
	}

	public void Stop()
	{
		_timer.Change(-1, -1);
	}

	public void Dispose()
	{
		_timer.Dispose();
	}
}
