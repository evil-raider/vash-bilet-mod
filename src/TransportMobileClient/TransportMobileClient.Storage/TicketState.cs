namespace TransportMobileClient.Storage;

public static class TicketState
{
	public const int Unsent = 0;

	public const int Confirmed = 1;

	public const int CancellationRequested = 2;

	public const int Cancelled = 3;
}
