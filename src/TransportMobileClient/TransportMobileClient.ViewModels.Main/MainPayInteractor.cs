using System;
using System.Threading.Tasks;
using NLog;
using Prism.Navigation;
using TransportMobileClient.Events;
using TransportMobileClient.Storage;
using TransportMobileClient.Utils;

namespace TransportMobileClient.ViewModels.Main;

public class MainPayInteractor : InteractorBase
{
	private class PreconditionException : Exception
	{
		public PreconditionException(string message)
			: base(message)
		{
		}
	}

	private static readonly ILogger Log = Logs.Get<MainPayInteractor>();

	private readonly IUserDataStorage _userData;

	private readonly SqliteRepository _rep;

	private readonly IAppDialogService _dialogs;

	private readonly INavigationService _navigation;

	private readonly IEvents _events;

	public event Func<Task> ResetRouteAndUpdateRequested;

	public MainPayInteractor(IUserDataStorage userData, SqliteRepository rep, IAppDialogService dialogs, INavigationService navigation, IEvents events)
	{
		_userData = userData;
		_rep = rep;
		_dialogs = dialogs;
		_navigation = navigation;
		_events = events;
	}

	public async Task Run(PayParams ps)
	{
		if (!IsBusy)
		{
			try
			{
				await ShowBusy("Оплата проезда...");
				await PayImpl(ps);
				await HideBusy();
			}
			catch (PreconditionException ex)
			{
				await HideBusy();
				await _dialogs.ShowError(ex.Message);
			}
			catch (Exception exception)
			{
				await HideBusy();
				Log.Error(exception, "Ticket payment failed");
				await _dialogs.ShowError("Неожиданная ошибка оплаты проезда");
			}
		}
	}

	private async Task PayImpl(PayParams ps)
	{
		string phoneNumber = await _userData.GetVerifiedPhoneNumber();
		Ticket ticket = await _rep.Tickets.GetLastTicket(phoneNumber);
		CheckPreconditions(ticket?.State);
		Ticket newTicket = await NewTicket(ps, phoneNumber, ((object)ticket == null) ? 1 : (ticket.Id + 1));
		await AddNewTicket(newTicket);
		await ShowNewTicket(newTicket);
	}

	private static void CheckPreconditions(int? lastTicketState)
	{
		bool flag;
		switch (lastTicketState)
		{
		case 0:
		case 2:
			flag = true;
			break;
		default:
			flag = false;
			break;
		}
		if (flag)
		{
			throw new PreconditionException("Нельзя оплатить новый билет, пока оформляется старый");
		}
	}

	private async Task AddNewTicket(Ticket newTicket)
	{
		await _rep.Tickets.AddNew(newTicket);
		Log.Debug($"Билет для оформления добавлен в БД-очередь: {newTicket.SerialNumber}.{newTicket.OrderNumber} {newTicket}");
		_events.Publish(new TicketAddedEvent(newTicket.Id));
	}

	private async Task ShowNewTicket(Ticket ticket)
	{
		await _navigation.ShowTicket(ticket, TicketVmActionOnConfirmation.None);
		await ResetRouteAndUpdateRequested();
	}

	private async Task<Ticket> NewTicket(PayParams ps, string phoneNumber, int orderNumber)
	{
		int registrationNumber = await _userData.GetRegistrationNumber();
		string clientId = await _userData.GetClientId();
		decimal balance = await _userData.GetWalletBalance(phoneNumber);
		bool isDirectPayment = IsDirectPayment.ForRoutePayment(ps.State.Route, ps.State.Zone, ps.Pass == null, balance);
		return NewTicket(ps, phoneNumber, orderNumber, registrationNumber, clientId, isDirectPayment);
	}

	private static Ticket NewTicket(PayParams ps, string phoneNumber, int orderNumber, int registrationNumber, string clientId, bool isDirectPayment)
	{
		return new Ticket
		{
			OrderNumber = orderNumber,
			SerialNumber = string.Format("{0}-{1:D2}", phoneNumber.Replace("+7", ""), registrationNumber),
			DateStart = DateTimeOffset.Now,
			Price = (ps.State.Zone?.Price ?? ps.State.Route.Price),
			RouteName = ps.State.Route.Name,
			OrganizationName = ps.State.Route.CarrierName,
			TransactionId = Guid.NewGuid(),
			WalletNumber = clientId,
			RegionId = ps.State.Route.RegionId,
			CarrierId = ps.State.Route.CarrierId,
			RouteId = ps.State.Route.RouteId,
			PhoneNumber = phoneNumber,
			RouteType = ps.State.Route.Type,
			TransportType = ps.State.RouteQr.VehicleType,
			VehicleId = ps.State.RouteQr.VehicleId,
			PassId = ps.Pass?.LongTicketTypeId,
			ActivePassId = ps.Pass?.Id,
			IsDirectPayment = isDirectPayment,
			StartBusStop = ps.State.Zone?.InStop?.Name,
			EndBusStop = ps.State.Zone?.OutStop?.Name,
			InStopNumber = ps.State.Zone?.InStop?.Number,
			OutStopNumber = ps.State.Zone?.OutStop?.Number,
			IsForwardDirection = ps.State.Zone?.IsForwardDirection
		};
	}
}
