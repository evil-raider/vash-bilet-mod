using System.Collections.Generic;
using System.Linq;

namespace TransportMobileClient.Storage.Zones;

public class ZoneDirectionTariff
{
	public List<StopTariff> Tariffs { get; set; } = new List<StopTariff>();

	public bool TryGetTariffByStopNumber(int stopNumber, out StopTariff stopTariff)
	{
		stopTariff = Tariffs.SingleOrDefault((StopTariff tariff) => tariff.StopNumber == stopNumber);
		return stopTariff != null;
	}
}
