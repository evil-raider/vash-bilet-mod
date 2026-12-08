using System.Collections.Generic;

namespace TransportMobileClient.Storage.Zones;

public class StopTariff
{
	public int StopNumber { get; set; }

	public List<ZoneRidePrice> RidePrices { get; set; } = new List<ZoneRidePrice>();
}
