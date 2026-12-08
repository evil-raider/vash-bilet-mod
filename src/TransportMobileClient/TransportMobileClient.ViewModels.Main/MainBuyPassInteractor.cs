using System;
using System.Threading.Tasks;
using NLog;
using Prism.Navigation;
using TransportMobileClient.Events;
using TransportMobileClient.Storage;
using TransportMobileClient.Utils;

namespace TransportMobileClient.ViewModels.Main;

internal class MainBuyPassInteractor : InteractorBase, IMainBuyPassInteractor, IInteractorBase
{
	private class PreconditionException : Exception
	{
		public PreconditionException(string message)
			: base(message)
		{
		}
	}

	private static readonly ILogger Log = Logs.Get<MainBuyPassInteractor>();

	private readonly IUserDataStorage _userData;

	private readonly SqliteRepository _rep;

	private readonly IAppDialogService _dialogs;

	private readonly INavigationService _navigation;

	private readonly IEvents _events;

	public MainBuyPassInteractor(IUserDataStorage userData, SqliteRepository rep, IAppDialogService dialogs, INavigationService navigation, IEvents events)
	{
		_userData = userData;
		_rep = rep;
		_dialogs = dialogs;
		_navigation = navigation;
		_events = events;
	}

	public async Task Run(RouteState routeState, Pass passForBuying, TicketVmActionOnConfirmation onConfirmationAction, DateTimeOffset? expectedTicketStartDateTime = null, int customRegionId = 0)
	{
		if (IsBusy)
		{
			return;
		}
		try
		{
			if (passForBuying == null)
			{
				throw new ArgumentNullException("passForBuying");
			}
			await ShowBusy("Покупка проездного...");
			await BuyImpl(routeState, passForBuying, onConfirmationAction, expectedTicketStartDateTime, customRegionId);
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
			Log.Error(exception, "Pass buying failed");
			await _dialogs.ShowError("Неожиданная ошибка покупки проездного");
		}
	}

	private async Task BuyImpl(RouteState routeState, Pass passForBuying, TicketVmActionOnConfirmation onConfirmationAction, DateTimeOffset? expectedTicketStartDateTime, int customRegionId)
	{
		string phoneNumber = await _userData.GetVerifiedPhoneNumber();
		Ticket ticket = await _rep.Tickets.GetLastTicket(phoneNumber);
		CheckPreconditions(ticket?.State);
		Ticket newTicket = await NewTicket(routeState, passForBuying, phoneNumber, ((object)ticket == null) ? 1 : (ticket.Id + 1), expectedTicketStartDateTime, customRegionId);
		await AddNewTicket(newTicket);
		await ShowNewTicket(newTicket, onConfirmationAction);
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
			throw new PreconditionException("Нельзя купить проездной, пока оформляется старый билет/проездной");
		}
	}

	private async Task AddNewTicket(Ticket newTicket)
	{
		await _rep.Tickets.Add(newTicket);
		Log.Debug($"Проездной для оформления добавлен в БД-очередь: {newTicket.SerialNumber}.{newTicket.OrderNumber} {newTicket}");
		_events.Publish(new TicketAddedEvent(newTicket.Id));
	}

	private Task ShowNewTicket(Ticket ticket, TicketVmActionOnConfirmation onConfirmationAction)
	{
		return _navigation.ShowTicket(ticket, onConfirmationAction);
	}

	private async Task<Ticket> NewTicket(RouteState routeState, Pass passForBuying, string phoneNumber, int orderNumber, DateTimeOffset? expectedTicketStartDateTime, int customRegionId)
	{
		int registrationNumber = await _userData.GetRegistrationNumber();
		string clientId = await _userData.GetClientId();
		string orgName = routeState?.Route?.CarrierName;
		if (orgName == null)
		{
			orgName = await _rep.Passes.GetOrgNameForBuyingPassWithoutSelectedRoute(passForBuying.Id);
		}
		return NewTicket(routeState, passForBuying, phoneNumber, registrationNumber, orderNumber, clientId, orgName, expectedTicketStartDateTime, await IsDirectPayment(phoneNumber, passForBuying), customRegionId);
	}

	private async Task<bool> IsDirectPayment(string phoneNumber, Pass passForBuying)
	{
		return TransportMobileClient.ViewModels.IsDirectPayment.ForPassBuying(passForBuying, await _userData.GetWalletBalance(phoneNumber));
	}

	private static Ticket NewTicket(RouteState s, Pass passForBuying, string phoneNumber, int registrationNumber, int orderNumber, string clientId, string orgName, DateTimeOffset? expectedTicketStartDateTime, bool isDirectPayment, int customRegionId)
	{
		return new Ticket
		{
			TransactionId = Guid.NewGuid(),
			PassId = passForBuying.Id,
			Price = passForBuying.Price,
			SerialNumber = phoneNumber.Replace("+7", "") + "-" + registrationNumber.ToString("D2"),
			OrderNumber = orderNumber,
			PhoneNumber = phoneNumber,
			DateStart = DateTimeOffset.Now,
			ExpectedTicketStartDateTime = expectedTicketStartDateTime,
			IsDirectPayment = isDirectPayment,
			WalletNumber = clientId,
			RouteName = (s?.Route?.Name ?? ""),
			OrganizationName = orgName,
			RegionId = ((customRegionId > 0) ? customRegionId : (s?.Route?.RegionId).GetValueOrDefault()),
			CarrierId = (s?.Route?.CarrierId).GetValueOrDefault(),
			RouteId = (s?.Route?.RouteId).GetValueOrDefault(),
			RouteType = (s?.Route?.Type).GetValueOrDefault(),
			TransportType = s?.RouteQr?.VehicleType,
			VehicleId = (s?.RouteQr?.VehicleId ?? "")
		};
	}
}
