using System;
using System.Collections.Generic;
using System.Linq;
using Server.Client.Models;
using TransportMobileClient.Storage;

namespace TransportMobileClient.Services.Workers.ActiveSbpSubscriptions;

internal static class ActiveSbpSubscriptionsWorkerMapper
{
	public static StandartRequest NewActiveSbpSubscriptionsRequest(string phoneNumber, int currentTariffsVersion, DateTimeOffset now)
	{
		return new StandartRequest
		{
			PhoneNumber = phoneNumber,
			TariffsFileVersion = currentTariffsVersion,
			DeviceTime = now
		};
	}

	public static IEnumerable<ActiveSbpSubscription> MapToStorageActiveSbpSubscription(this IEnumerable<int> carrierIds, string phoneNumber)
	{
		return carrierIds?.Select((int x) => new ActiveSbpSubscription
		{
			PhoneNumber = phoneNumber,
			CarrierId = x
		});
	}
}
