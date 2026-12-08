using System;
using TransportMobileClient.Storage;

namespace TransportMobileClient.ViewModels;

internal static class TicketExtensions
{
	public static TicketStates GetTicketState(this Ticket ticket, DateTimeOffset now)
	{
		bool flag = now < ticket.DateStart.AddHours(1.0);
		return ticket.State switch
		{
			0 => TicketStates.Unsent, 
			2 => TicketStates.CancellationRequested, 
			3 => TicketStates.Cancelled, 
			1 => flag ? TicketStates.Confirmed : TicketStates.ConfirmedButOld, 
			_ => throw new ArgumentException($"Unknown ticket state {ticket.State}"), 
		};
	}
}
