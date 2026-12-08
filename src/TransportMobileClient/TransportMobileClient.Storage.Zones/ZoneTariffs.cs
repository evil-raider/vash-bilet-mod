using System.Collections.Generic;

namespace TransportMobileClient.Storage.Zones;

public class ZoneTariffs
{
	public List<ZoneStop> Stops { get; set; } = new List<ZoneStop>();

	public ZoneDirectionTariff Forward { get; set; } = new ZoneDirectionTariff();

	public ZoneDirectionTariff Backward { get; set; } = new ZoneDirectionTariff();
}
