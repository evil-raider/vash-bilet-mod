using System;
using System.Threading.Tasks;
using NLog;
using TransportMobileClient.Services.Workers.TicketSender;
using TransportMobileClient.Storage;
using TransportMobileClient.Utils;

namespace TransportMobileClient.ViewModels.Main;

public class MainPayTypeSelectionVisibility
{
	private static readonly ILogger Log = Logs.Get<MainPayTypeSelectionVisibility>();

	private readonly SqliteRepository _rep;

	private readonly IUserDataStorage _userData;

	public MainPayTypeSelectionVisibility(SqliteRepository rep, IUserDataStorage userData)
	{
		_rep = rep;
		_userData = userData;
	}

	public async Task<bool> Invoke(PassForPayment passForPayment, string selectedVehicleId)
	{
		if (passForPayment == null)
		{
			Log.Debug("Invoke(): result=false (нет проездного для оплаты)");
			return false;
		}
		TicketRepository tickets = _rep.Tickets;
		foreach (Ticket item in await tickets.GetRecentTicketsPayedWithPass(await _userData.GetVerifiedPhoneNumber(), DateTimeOffset.Now.AddHours(-1.0)))
		{
			if (await CheckRecentTicket(item, selectedVehicleId))
			{
				return true;
			}
		}
		return false;
	}

	private async Task<bool> CheckRecentTicket(Ticket recentTicket, string selectedVehicleId)
	{
		Pass pass = await _rep.Passes.ById(recentTicket.PassId.GetValueOrDefault());
		if (pass == null)
		{
			return LogFalseResult(recentTicket, $"не найден проездной с PassId={recentTicket.PassId.GetValueOrDefault()}");
		}
		if (recentTicket.VehicleId != selectedVehicleId)
		{
			return LogFalseResult(recentTicket, "разные ТС: OldRouteId=" + recentTicket.VehicleId + " NewRouteId=" + selectedVehicleId);
		}
		bool flag = !pass.IsByCount;
		bool isDelayedActivation = pass.IsDelayedActivation;
		bool flag2 = flag | isDelayedActivation;
		Log.Debug($"Recent ticket checking: result={flag2} hasNoLimit={flag} isDelayedActivation={isDelayedActivation}");
		return flag2;
	}

	private static bool LogFalseResult(Ticket recentTicket, string reason)
	{
		Log.Debug("Recent ticket checking: result=false Ticket=" + recentTicket.ForLog() + " (" + reason + ")");
		return false;
	}
}
