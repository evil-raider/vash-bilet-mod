using System;
using System.Collections.Generic;
using System.Linq;
using Server.Client.Models;
using TransportMobileClient.Storage;

namespace TransportMobileClient.Services.Workers.ActivePasses;

internal static class ActivePassesWorkerMapper
{
	public static GetLongTicketsRequest NewActivePassesRequest(string phoneNumber, int currentTariffsVersion, DateTimeOffset now)
	{
		return new GetLongTicketsRequest
		{
			PhoneNumber = phoneNumber,
			TariffsFileVersion = currentTariffsVersion,
			DeviceTime = now
		};
	}

	public static IEnumerable<ActivePass> MapToStoragePasses(this IEnumerable<LongTicket> tickets, string phoneNumber)
	{
		return tickets?.Select((LongTicket x) => x.ToStorage(phoneNumber));
	}
}
