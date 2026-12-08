using System;
using System.Threading;
using System.Threading.Tasks;
using NLog;
using TransportMobileClient.Events;
using TransportMobileClient.Utils;

namespace TransportMobileClient.Services.Workers.TicketSender;

public class TicketsSenderServerWorker
{
	private static readonly ILogger Log = Logs.Get<TicketsSenderServerWorker>();

	private readonly IEvents _events;

	private readonly ITasking _tasking;

	private readonly ITicketsSenderServerWorkerIteration _iteration;

	private Task _task;

	private CancellationTokenSource _cts;

	private IDisposable _ticketAddedSubscription;

	public TicketsSenderServerWorker(IEvents events, ITasking tasking, ITicketsSenderServerWorkerIteration iteration)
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
		_ticketAddedSubscription = _events.Subscribe((TicketAddedEvent _) =>
		{
			Log.Debug("Получен запрос на форсированную отправку билета");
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
		_ticketAddedSubscription.Dispose();
		_ticketAddedSubscription = null;
		Log.Debug("! Фоновая отправка билетов завершена");
	}

	private async Task Loop(CancellationToken cancel)
	{
		try
		{
			while (!cancel.IsCancellationRequested)
			{
				await _iteration.Execute(cancel);
			}
			Log.Debug("Фоновая отправка билетов завершается");
		}
		catch (Exception ex)
		{
			if (ex is OperationCanceledException)
			{
				Log.Debug("Фоновая отправка билетов завершается: отмена");
			}
			else
			{
				Log.Error(ex, "Фоновая отправка билетов завершается: ошибка");
			}
		}
	}
}
