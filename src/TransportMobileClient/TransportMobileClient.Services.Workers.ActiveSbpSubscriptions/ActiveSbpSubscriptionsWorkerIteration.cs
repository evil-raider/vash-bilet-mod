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

namespace TransportMobileClient.Services.Workers.ActiveSbpSubscriptions;

internal class ActiveSbpSubscriptionsWorkerIteration : IActiveSbpSubscriptionsWorkerIteration
{
	private static readonly ILogger Log = Logs.Get<ActiveSbpSubscriptionsWorkerIteration>();

	public static readonly TimeSpan IntervalBetweenIterations = TimeSpan.FromSeconds(30.0);

	private readonly IEvents _events;

	private readonly IServerClient _server;

	private readonly SqliteRepository _rep;

	private readonly ITasking _tasking;

	private readonly IUserDataStorage _userData;

	public CancellationTokenSource ForceNext { get; private set; }

	public ActiveSbpSubscriptionsWorkerIteration(IEvents events, IServerClient server, SqliteRepository rep, ITasking tasking, IUserDataStorage userData)
	{
		_events = events;
		_server = server;
		_rep = rep;
		_tasking = tasking;
		_userData = userData;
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
				ActiveSbpSubscription[] subscriptions = await GetActiveSubscriptionsFromServer(await _userData.GetVerifiedPhoneNumber(), cancel);
				await _rep.ActiveSbpSubscriptions.UpdateAll(subscriptions, cancel);
				_events.Publish<ActiveSbpSubscriptionsUpdated>();
			}
			catch (OperationCanceledException)
			{
				if (cancel.IsCancellationRequested)
				{
					throw;
				}
				Log.Error("Ошибка обновления активных СБП-подписок: нет связи с сервером");
			}
			catch (Exception exception)
			{
				Log.Error(exception, "Ошибка обновления активных СБП-подписок");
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

	private async Task<ActiveSbpSubscription[]> GetActiveSubscriptionsFromServer(string phoneNumber, CancellationToken cancel)
	{
		StandartRequest request = ActiveSbpSubscriptionsWorkerMapper.NewActiveSbpSubscriptionsRequest(phoneNumber, await _rep.KeyValues.GetTariffsVersion(), DateTimeOffset.Now);
		return (await _server.GetDirectPaymentActiveSubscriptions(request, cancel)).ActiveSubscriptionCarrierIds.MapToStorageActiveSbpSubscription(phoneNumber).ToArray();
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
