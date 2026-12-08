using TransportMobileClient.Storage;

namespace TransportMobileClient.Services.Workers.TicketSender;

internal static class TicketSenderExtensions
{
	public static string ForLog(this Ticket t)
	{
		return $"{t.Id} {t.SerialNumber}.{t.OrderNumber}";
	}

	public static string GetKind(this Ticket t)
	{
		if (!t.IsPassForBuying)
		{
			return "Билет";
		}
		return "Проездной";
	}
}
