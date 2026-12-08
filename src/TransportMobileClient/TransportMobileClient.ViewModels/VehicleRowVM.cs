using TransportMobileClient.Storage;

namespace TransportMobileClient.ViewModels;

public class VehicleRowVM
{
	public string Number { get; }

	public Route Route { get; }

	public VehicleRowVM(string number, Route route)
	{
		Number = number;
		Route = route;
	}
}
