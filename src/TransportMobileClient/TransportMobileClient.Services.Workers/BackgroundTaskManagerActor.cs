using System;
using System.Collections.Concurrent;
using System.Threading.Tasks;
using NLog;
using TransportMobileClient.Utils;

namespace TransportMobileClient.Services.Workers;

public class BackgroundTaskManagerActor : IBackgroundTaskManagerActor
{
	private enum Event
	{
		Start,
		Stop,
		Pause,
		Resume
	}

	private static readonly ILogger Log = Logs.Get<BackgroundTaskManagerActor>();

	private readonly BlockingCollection<Event> _eventQueue = new BlockingCollection<Event>();

	private readonly IBackgroundServerWorker _backgroundTaskManager;

	public BackgroundTaskManagerActor(IBackgroundServerWorker backgroundTaskManager)
	{
		_backgroundTaskManager = backgroundTaskManager;
		Task.Run((Func<Task>)Loop);
	}

	private async Task Loop()
	{
		while (true)
		{
			Log.Debug("Before take");
			Event obj = _eventQueue.Take();
			Log.Debug($"After take: {obj}");
			switch (obj)
			{
			case Event.Start:
				_backgroundTaskManager.Start();
				break;
			case Event.Stop:
				await _backgroundTaskManager.Stop();
				break;
			case Event.Resume:
				_backgroundTaskManager.Resume();
				break;
			case Event.Pause:
				await _backgroundTaskManager.Pause();
				break;
			default:
				throw new ArgumentOutOfRangeException();
			}
		}
	}

	public void Start()
	{
		_eventQueue.Add(Event.Start);
	}

	public void Stop()
	{
		_eventQueue.Add(Event.Stop);
	}

	public void Pause()
	{
		_eventQueue.Add(Event.Pause);
	}

	public void Resume()
	{
		_eventQueue.Add(Event.Resume);
	}
}
