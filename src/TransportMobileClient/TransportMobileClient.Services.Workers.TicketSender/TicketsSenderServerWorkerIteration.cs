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

namespace TransportMobileClient.Services.Workers.TicketSender;

internal class TicketsSenderServerWorkerIteration : ITicketsSenderServerWorkerIteration
{
	private static readonly ILogger Log = Logs.Get<TicketsSenderServerWorkerIteration>();

	public static readonly TimeSpan IntervalBetweenIterations = TimeSpan.FromSeconds(2.0);

	public static readonly TimeSpan IntervalBetweenIterationsIfError = TimeSpan.FromSeconds(15.0);

	private readonly IServerClient _server;

	private readonly SqliteRepository _rep;

	private readonly ITasking _tasking;

	private readonly IDirectPaymentSender _directPaymentSender;

	private readonly IEvents _events;

	public CancellationTokenSource ForceNext { get; private set; }

	public TicketsSenderServerWorkerIteration(IEvents events, IServerClient server, SqliteRepository rep, ITasking tasking, IDirectPaymentSender directPaymentSender)
	{
		_events = events;
		_server = server;
		_rep = rep;
		_tasking = tasking;
		_directPaymentSender = directPaymentSender;
	}

	public void RecreateForceNext()
	{
		ForceNext?.Dispose();
		ForceNext = new CancellationTokenSource();
	}

	public async Task Execute(CancellationToken cancel)
	{
		try
		{
			Ticket[] array = await GetUnsentTickets(cancel);
			foreach (Ticket ticket in array)
			{
				await ProcessUnsentTicket(ticket, cancel);
			}
			await WaitBetweenIterations(IntervalBetweenIterations);
		}
		catch (OperationCanceledException ex)
		{
			if (cancel.IsCancellationRequested)
			{
				ExceptionDispatchInfo.Capture((ex as Exception) ?? throw ex).Throw();
			}
			Log.Error("Ошибка отправки билетов/проездных: нет связи с сервером");
			await WaitBetweenIterations(IntervalBetweenIterationsIfError);
		}
		catch (Exception exception)
		{
			Log.Error(exception, "Ошибка отправки билетов/проездных");
			await WaitBetweenIterations(IntervalBetweenIterationsIfError);
		}
	}

	private async Task<Ticket[]> GetUnsentTickets(CancellationToken cancel)
	{
		Ticket[] array = await _rep.Tickets.GetUnsentTickets();
		if (array.Length != 0)
		{
			Log.Debug($"Отправляем неотправленные билеты/проездные: count={array.Length}");
		}
		cancel.ThrowIfCancellationRequested();
		return array;
	}

	private async Task ProcessUnsentTicket(Ticket ticket, CancellationToken cancel)
	{
		if (ticket.IsDirectPayment)
		{
			await ProcessUnsentDirectTicket(ticket, cancel);
		}
		else
		{
			await ProcessUnsentWalletTicket(ticket, cancel);
		}
	}

	private async Task ProcessUnsentDirectTicket(Ticket ticket, CancellationToken cancel)
	{
		int tariffsFileVer = await _rep.KeyValues.GetTariffsVersion();
		await _directPaymentSender.Invoke(ticket, tariffsFileVer, cancel);
	}

	private async Task ProcessUnsentWalletTicket(Ticket ticket, CancellationToken cancel)
	{
		try
		{
			int tariffsFileVer = await _rep.KeyValues.GetTariffsVersion();
			if (ticket.State == 0)
			{
				await PayTicket(ticket, tariffsFileVer, cancel);
			}
			else if (ticket.State == 2)
			{
				await CancelOrConfirmTicket(ticket, tariffsFileVer, cancel);
			}
		}
		catch (ResponseErrorException ex)
		{
			string text = (ticket.IsShort ? "билета" : "проездного");
			Log.Error(ex, "Ошибка отправки " + text + " " + ticket.ForLog() + " на сервер");
			int errorCode = ex.ErrorCode;
			bool flag = ((errorCode == 100 || errorCode == 1000) ? true : false);
			bool logout = flag;
			await CancelTicketLocally(ticket, ex.ErrorDescription, logout);
		}
	}

	private async Task PayTicket(Ticket ticket, int tariffsFileVer, CancellationToken cancel)
	{
		if (ticket.IsShort || ticket.IsPassForPayment)
		{
			await PayTicketOnServer(ticket, tariffsFileVer, cancel);
		}
		else
		{
			if (!ticket.IsPassForBuying)
			{
				throw new InvalidOperationException($"Неподдерживаемый вид билета: {ticket}");
			}
			await BuyPassOnServer(ticket, tariffsFileVer, cancel);
		}
		await _rep.Tickets.Update(ticket);
		Log.Debug(ticket.GetKind() + " подтверждён: " + ticket.ForLog());
		_events.Publish(new TicketConfirmedEvent(ticket.Id));
	}

	private async Task PayTicketOnServer(Ticket ticket, int tariffsFileVer, CancellationToken cancel)
	{
		PaymentRequest request = TicketsSenderServerWorkerMapper.NewPaymentRequest(ticket, tariffsFileVer, DateTimeOffset.Now);
		TicketsSenderServerWorkerMapper.UpdateTicketFromResponse(ticket, await _server.Payment(request, cancel));
	}

	private async Task BuyPassOnServer(Ticket ticket, int tariffsFileVer, CancellationToken cancel)
	{
		PurchaseLongTicketRequest request = TicketsSenderServerWorkerMapper.NewPurchaseLongTicketRequest(ticket, tariffsFileVer, DateTimeOffset.Now);
		TicketsSenderServerWorkerMapper.UpdateTicketFromResponse(ticket, await _server.PurchaseLongTicket(request, cancel));
	}

	private async Task CancelOrConfirmTicket(Ticket ticket, int tariffsFileVer, CancellationToken cancel)
	{
		CheckIfPaymentExistsRequest request = TicketsSenderServerWorkerMapper.NewCheckIfPaymentExistsRequest(ticket, tariffsFileVer, DateTimeOffset.Now);
		CheckIfPaymentExistsResponse checkIfPaymentExistsResponse = await _server.CheckIfPaymentExists(request, cancel);
		if (checkIfPaymentExistsResponse.PaymentExists)
		{
			await ConfirmTicketLocally(ticket, checkIfPaymentExistsResponse);
		}
		else
		{
			await CancelTicketLocally(ticket, ticket.GetKind() + " отменён пользователем.");
		}
	}

	private async Task ConfirmTicketLocally(Ticket ticket, CheckIfPaymentExistsResponse response)
	{
		TicketsSenderServerWorkerMapper.UpdateTicketFromResponse(ticket, response);
		await _rep.Tickets.Update(ticket);
		Log.Debug(ticket.GetKind() + " подтверждён: " + ticket.ForLog());
		_events.Publish(new TicketConfirmedEvent(ticket.Id));
	}

	private async Task CancelTicketLocally(Ticket ticket, string reason, bool logout = false)
	{
		await _rep.Tickets.Cancel(ticket);
		Log.Debug(ticket.GetKind() + " отменён: " + ticket.ForLog() + " | " + reason);
		_events.Publish(new TicketCancelledEvent(ticket, reason, logout));
	}

	private async Task WaitBetweenIterations(TimeSpan delay)
	{
		try
		{
			await _tasking.Delay(delay, ForceNext.Token);
		}
		catch (OperationCanceledException)
		{
			RecreateForceNext();
		}
	}
}
