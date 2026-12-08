using System;
using System.Runtime.ExceptionServices;
using System.Threading;
using System.Threading.Tasks;
using NLog;
using Server.Client;
using Server.Client.Models;
using TransportMobileClient.Events;
using TransportMobileClient.Storage;
using TransportMobileClient.Utils;

namespace TransportMobileClient.Services.Workers.CardIncrements;

internal class CardIncrementsWorkerIteration : ICardIncrementsWorkerIteration
{
	private static readonly ILogger Log = Logs.Get<CardIncrementsWorkerIteration>();

	public static readonly TimeSpan IntervalBetweenIterations = TimeSpan.FromSeconds(20.0);

	private readonly IEvents _events;

	private readonly IServerClient _server;

	private readonly SqliteRepository _rep;

	private readonly ITasking _tasking;

	private readonly IUserDataStorage _userData;

	public CancellationTokenSource ForceNext { get; private set; }

	public CardIncrementsWorkerIteration(IEvents events, IServerClient server, SqliteRepository rep, ITasking tasking, IUserDataStorage userData)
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
			_ = 3;
			try
			{
				string phoneNumber = await _userData.GetVerifiedPhoneNumber();
				foreach (CardIncrement lastIncrement in await _rep.CardIncrements.GetProcessingCardIncrements(phoneNumber))
				{
					CardIncrement status = await GetCardIncrementStatusFromServer(phoneNumber, lastIncrement.Id, cancel);
					if (status.Status != lastIncrement.Status)
					{
						await _rep.CardIncrements.Update(status);
						_events.Publish(new CardIncrementStateUpdatedEvent(status));
					}
				}
			}
			catch (OperationCanceledException)
			{
				if (cancel.IsCancellationRequested)
				{
					throw;
				}
				Log.Error("Ошибка обновления статуса пополнения карт: нет связи с сервером");
			}
			catch (Exception exception)
			{
				Log.Error(exception, "Ошибка обновления статуса пополнения карт");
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

	private async Task<CardIncrement> GetCardIncrementStatusFromServer(string phoneNumber, int cardIncrementId, CancellationToken cancel)
	{
		GetCardIncrementStatusRequest request = NewCardIncrementsRequest(cardIncrementId, phoneNumber, await _rep.KeyValues.GetTariffsVersion(), DateTimeOffset.Now);
		return (await _server.GetCardIncrementStatus(request, cancel)).IncrementDto.ToStorage(phoneNumber);
	}

	public static GetCardIncrementStatusRequest NewCardIncrementsRequest(int id, string phoneNumber, int currentTariffsVersion, DateTimeOffset now)
	{
		return new GetCardIncrementStatusRequest
		{
			Id = id,
			PhoneNumber = phoneNumber,
			TariffsFileVersion = currentTariffsVersion,
			DeviceTime = now
		};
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
