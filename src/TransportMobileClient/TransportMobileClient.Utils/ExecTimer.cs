using System;
using System.Diagnostics;

namespace TransportMobileClient.Utils;

public class ExecTimer : IDisposable
{
	private readonly Stopwatch _stopwatch;

	private readonly Action<ExecTimer> _onStop;

	public long ElapsedMs => _stopwatch.ElapsedMilliseconds;

	private ExecTimer(Action<ExecTimer> onStop)
	{
		_onStop = onStop;
		_stopwatch = Stopwatch.StartNew();
	}

	public static ExecTimer Start(Action<ExecTimer> onStop)
	{
		return new ExecTimer(onStop);
	}

	public void Dispose()
	{
		_stopwatch.Stop();
		_onStop(this);
	}
}
