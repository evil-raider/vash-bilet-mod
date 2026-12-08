using System;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Threading;
using System.Threading.Tasks;
using NLog;
using Server.Client;
using Server.Client.Models;
using TransportMobileClient.Events;
using TransportMobileClient.Storage;
using TransportMobileClient.Utils;

namespace TransportMobileClient.Services.Workers.ActivePasses;

internal class ActivePassesWorkerIteration : IActivePassesWorkerIteration
{
	private static readonly ILogger Log = Logs.Get<ActivePassesWorkerIteration>();

	public static readonly TimeSpan IntervalBetweenIterations = TimeSpan.FromSeconds(30.0);

	private readonly IEvents _events;

	private readonly IServerClient _server;

	private readonly SqliteRepository _rep;

	private readonly ITasking _tasking;

	private readonly IUserDataStorage _userData;

	private readonly IActivePassesWorkerCache _activePassesCache;

	public CancellationTokenSource ForceNext { get; private set; }

	public ActivePassesWorkerIteration(IEvents events, IServerClient server, SqliteRepository rep, ITasking tasking, IUserDataStorage userData, IActivePassesWorkerCache activePassesCache)
	{
		_events = events;
		_server = server;
		_rep = rep;
		_tasking = tasking;
		_userData = userData;
		_activePassesCache = activePassesCache;
	}

	public void RecreateForceNext()
	{
		ForceNext?.Dispose();
		ForceNext = new CancellationTokenSource();
	}

	public async Task Execute(CancellationToken cancel)
	{
		Exception obj = null;
		try
		{
			_ = 2;
			try
			{
				string phoneNumber = await _userData.GetVerifiedPhoneNumber();
				ActivePass[] actualPasses = await GetActivePassesFromServer(phoneNumber, cancel);
				await _activePassesCache.Update(actualPasses, phoneNumber, cancel);
				_events.Publish<ActivePassesUpdated>();
			}
			catch (OperationCanceledException)
			{
				if (cancel.IsCancellationRequested)
				{
					throw;
				}
				Log.Error("Ошибка обновления активных проездных: нет связи с сервером");
			}
			catch (Exception exception)
			{
				Log.Error(exception, "Ошибка обновления активных проездных");
			}
		}
		catch (Exception obj2)
		{
			obj = obj2;
		}
		await WaitBetweenIterations();
		Exception obj3 = obj;
		if (obj3 != null)
		{
			ExceptionDispatchInfo.Capture(obj3).Throw();
		}
	}

	private async Task<ActivePass[]> GetActivePassesFromServer(string phoneNumber, CancellationToken cancel)
	{
		GetLongTicketsRequest request = ActivePassesWorkerMapper.NewActivePassesRequest(phoneNumber, await _rep.KeyValues.GetTariffsVersion(), DateTimeOffset.Now);
		return (await _server.GetLongTickets(request, cancel)).LongTickets.MapToStoragePasses(phoneNumber).ToArray();
	}

	private async Task WaitBetweenIterations()
	{
		try
		{
			await _tasking.Delay(IntervalBetweenIterations, ForceNext.Token);
		}
		catch (OperationCanceledException)
		{
			RecreateForceNext();
		}
	}
}
