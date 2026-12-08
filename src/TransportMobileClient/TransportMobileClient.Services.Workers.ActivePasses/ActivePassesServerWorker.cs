using System;
using System.Threading;
using System.Threading.Tasks;
using NLog;
using TransportMobileClient.Events;
using TransportMobileClient.Utils;

namespace TransportMobileClient.Services.Workers.ActivePasses;

public class ActivePassesServerWorker
{
	private static readonly ILogger Log = Logs.Get<ActivePassesServerWorker>();

	private readonly IEvents _events;

	private readonly ITasking _tasking;

	private readonly IActivePassesWorkerIteration _iteration;

	private Task _task;

	private CancellationTokenSource _cts;

	private IDisposable _forceUpdateSubscription;

	public ActivePassesServerWorker(IEvents events, ITasking tasking, IActivePassesWorkerIteration iteration)
	{
		_events = events;
		_tasking = tasking;
		_iteration = iteration;
	}

	public Task Start()
	{
		if (_task != null)
		{
			return _task;
		}
		_iteration.RecreateForceNext();
		_forceUpdateSubscription = _events.Subscribe((ForceActivePassesUpdate _) =>
		{
			Log.Debug("Получен запрос на форсированное обновление активных проездных");
			_iteration.ForceNext?.Cancel();
		});
		_cts?.Dispose();
		_cts = new CancellationTokenSource();
		return _task = Task.Run(() => Loop(_cts.Token));
	}

	public async Task Stop()
	{
		_cts.Cancel();
		_iteration.ForceNext?.Cancel();
		await _task;
		_task = null;
		_forceUpdateSubscription.Dispose();
		_forceUpdateSubscription = null;
		Log.Debug("! Фоновое обновление активных проездных завершено");
	}

	private async Task Loop(CancellationToken cancel)
	{
		_ = 1;
		try
		{
			await WaitBeforeLoop(cancel);
			while (!cancel.IsCancellationRequested)
			{
				await _iteration.Execute(cancel);
			}
			Log.Debug("Фоновое обновление активных проездных завершается");
		}
		catch (Exception ex)
		{
			if (ex is OperationCanceledException)
			{
				Log.Debug("Фоновое обновление активных проездных завершается: отмена");
			}
			else
			{
				Log.Error(ex, "Фоновое обновление активных проездных завершается: ошибка");
			}
		}
	}

	private async Task WaitBeforeLoop(CancellationToken cancel)
	{
		try
		{
			await _tasking.Delay(TimeSpan.FromSeconds(7.0), _iteration.ForceNext.Token);
		}
		catch (OperationCanceledException)
		{
			if (cancel.IsCancellationRequested)
			{
				throw;
			}
		}
	}
}
