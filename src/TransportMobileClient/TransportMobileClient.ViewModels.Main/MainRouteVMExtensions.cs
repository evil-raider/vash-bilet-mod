using TransportMobileClient.Storage;

namespace TransportMobileClient.ViewModels.Main;

internal static class MainRouteVMExtensions
{
	public static bool IsSameRouteAsBefore(bool isLastPaymentTicketVisible, bool hasOneActivePass, Ticket lastPaymentTicket, PassForPayment passForPayment, int selectedRouteId)
	{
		if (lastPaymentTicket == null || !isLastPaymentTicketVisible || selectedRouteId != lastPaymentTicket.RouteId)
		{
			return false;
		}
		if (lastPaymentTicket.IsShort)
		{
			return !hasOneActivePass;
		}
		if (lastPaymentTicket.IsLong & hasOneActivePass)
		{
			return lastPaymentTicket.ActivePassId == passForPayment.ActivePass.Id;
		}
		return false;
	}
}
