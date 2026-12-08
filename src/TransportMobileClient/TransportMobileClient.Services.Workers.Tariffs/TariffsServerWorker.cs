using System;
using System.Threading;
using System.Threading.Tasks;
using NLog;
using TransportMobileClient.Utils;

namespace TransportMobileClient.Services.Workers.Tariffs;

public class TariffsServerWorker
{
	private static readonly ILogger Log = Logs.Get<TariffsServerWorker>();

	private readonly ITariffsServerWorkerIteration _iteration;

	private readonly ITasking _tasking;

	private CancellationTokenSource _cts;

	private Task _task;

	public TariffsServerWorker(ITasking tasking, ITariffsServerWorkerIteration iteration)
	{
		_tasking = tasking;
		_iteration = iteration;
	}

	public Task Start()
	{
		if (_task != null)
		{
			return _task;
		}
		_cts = new CancellationTokenSource();
		return _task = Task.Run(() => Loop(_cts.Token));
	}

	public async Task Stop()
	{
		_cts.Cancel();
		await _task;
		_task = null;
		Log.Debug("! Фоновая проверка версии тарифов завершена");
	}

	private async Task Loop(CancellationToken cancel)
	{
		_ = 1;
		try
		{
			await _tasking.Delay(TimeSpan.FromSeconds(10.0), cancel);
			while (!cancel.IsCancellationRequested)
			{
				await _iteration.Execute(cancel);
			}
			Log.Debug("Фоновая проверка версии тарифов завершается");
		}
		catch (Exception ex)
		{
			if (ex is OperationCanceledException)
			{
				Log.Debug("Фоновая проверка версии тарифов завершается: отмена");
			}
			else
			{
				Log.Error(ex, "Фоновая проверка версии тарифов завершается: ошибка");
			}
		}
	}
}
