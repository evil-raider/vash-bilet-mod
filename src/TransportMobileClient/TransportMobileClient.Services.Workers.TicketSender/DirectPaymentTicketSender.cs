using System;
using System.Threading;
using System.Threading.Tasks;
using NLog;
using Server.Client;
using Server.Client.Models.DirectPayment;
using TransportMobileClient.Events;
using TransportMobileClient.Storage;
using TransportMobileClient.Utils;

namespace TransportMobileClient.Services.Workers.TicketSender;

public class DirectPaymentTicketSender : IDirectPaymentSender
{
	private static readonly ILogger Log = Logs.Get<DirectPaymentTicketSender>();

	private readonly SqliteRepository _rep;

	private readonly IEvents _events;

	private readonly IServerClient _server;

	public DirectPaymentTicketSender(SqliteRepository rep, IEvents events, IServerClient server)
	{
		_rep = rep;
		_events = events;
		_server = server;
	}

	public async Task Invoke(Ticket ticket, int tariffsFileVer, CancellationToken cancel)
	{
		if (ticket.State == 0)
		{
			await PayTicket(ticket, tariffsFileVer, cancel);
		}
		else if (ticket.State == 2)
		{
			await TryCancelTicket(ticket, tariffsFileVer, cancel);
		}
	}

	private async Task PayTicket(Ticket ticket, int tariffsFileVer, CancellationToken cancel)
	{
		if (!ticket.DirectPaymentId.HasValue)
		{
			await StartDirectPay(ticket, tariffsFileVer, cancel);
		}
		else
		{
			await UpdateDirectPayStatus(ticket, tariffsFileVer, cancel);
		}
	}

	private async Task StartDirectPay(Ticket ticket, int tariffsFileVer, CancellationToken cancel)
	{
		try
		{
			if (ticket.IsShort)
			{
				await StartDirectPayTicketOnServer(ticket, tariffsFileVer, cancel);
			}
			else
			{
				if (!ticket.IsPassForBuying)
				{
					throw new InvalidOperationException($"Неподдерживаемый вид билета: {ticket}");
				}
				await StartDirectBuyPassOnServer(ticket, tariffsFileVer, cancel);
			}
			Log.Debug(ticket.GetKind() + " отправлен на прямую оплату: " + ticket.ForLog());
			_events.Publish(new TicketDirectPaymentStarted(ticket.Id));
		}
		catch (ResponseErrorException ex)
		{
			string text = (ticket.IsShort ? "билета" : "проездного");
			Log.Error(ex, "Ошибка отправки на прямую оплату " + text + " " + ticket.ForLog());
			int errorCode = ex.ErrorCode;
			bool flag = ((errorCode == 100 || errorCode == 1000) ? true : false);
			bool logout = flag;
			await CancelTicketLocally(ticket, ex.ErrorDescription, logout);
		}
	}

	private async Task StartDirectPayTicketOnServer(Ticket ticket, int tariffsFileVer, CancellationToken cancel)
	{
		DirectPaymentStartRequest request = TicketsSenderServerWorkerMapper.NewDirectPaymentRequest(ticket, tariffsFileVer, DateTimeOffset.Now);
		TicketsSenderServerWorkerMapper.UpdateTicketFromResponse(ticket, await _server.StartDirectPayment(request, cancel));
		await _rep.Tickets.Update(ticket);
	}

	private async Task StartDirectBuyPassOnServer(Ticket ticket, int tariffsFileVer, CancellationToken cancel)
	{
		DirectPaymentStartLongTicketRequest request = TicketsSenderServerWorkerMapper.NewDirectPaymentLongTicketRequest(ticket, tariffsFileVer, DateTimeOffset.Now);
		TicketsSenderServerWorkerMapper.UpdateTicketFromResponse(ticket, await _server.StartDirectPaymentLongTicket(request, cancel));
		await _rep.Tickets.Update(ticket);
	}

	private async Task UpdateDirectPayStatus(Ticket ticket, int tariffsFileVer, CancellationToken cancel)
	{
		DirectPaymentStatusRequest request = TicketsSenderServerWorkerMapper.NewDirectPaymentStatusRequest(ticket, tariffsFileVer, DateTimeOffset.Now);
		DirectPaymentStatusResponse directPaymentStatusResponse = await _server.GetDirectPaymentStatus(request, cancel);
		if (TicketsSenderServerWorkerMapper.UpdateTicketFromResponse(ticket, directPaymentStatusResponse))
		{
			if (ticket.State == 1)
			{
				await _rep.Tickets.Update(ticket);
				Log.Debug(ticket.GetKind() + " подтверждён: " + ticket.ForLog());
				_events.Publish(new TicketConfirmedEvent(ticket.Id));
			}
			else
			{
				string text = ((directPaymentStatusResponse.Status == DirectPaymentStatusEnum.MoneyTransferError) ? ": ошибка на этапе снятия средств со счета клиента" : " пользователем");
				await CancelTicketLocally(ticket, ticket.GetKind() + " отменён" + text + ".", logout: false);
			}
		}
	}

	private async Task TryCancelTicket(Ticket ticket, int tariffsFileVer, CancellationToken cancel)
	{
		try
		{
			DirectPaymentCancelRequest request = TicketsSenderServerWorkerMapper.NewDirectPaymentCancelRequest(ticket, tariffsFileVer, DateTimeOffset.Now);
			await _server.CancelDirectPayment(request, cancel);
			await CancelTicketLocally(ticket, ticket.GetKind() + " отменён пользователем.", logout: false);
		}
		catch (ResponseErrorException exception)
		{
			string text = (ticket.IsShort ? "билета" : "проездного");
			Log.Error(exception, "Ошибка отмены " + text + " на сервере: статус измененён на Unsent | " + ticket.ForLog());
			ticket.State = 0;
			await _rep.Tickets.Update(ticket);
		}
	}

	private async Task CancelTicketLocally(Ticket ticket, string reason, bool logout)
	{
		await _rep.Tickets.Cancel(ticket);
		Log.Debug(ticket.GetKind() + " отменён локально: " + ticket.ForLog() + " | " + reason);
		_events.Publish(new TicketCancelledEvent(ticket, reason, logout));
	}
}
