using TransportMobileClient.Storage;

namespace TransportMobileClient.ViewModels;

public class SubRouteRowVM
{
	public Route Source { get; }

	public string Number { get; set; }

	public string Name { get; set; }

	public SubRouteRowVM(Route subRoute)
	{
		string[] array = subRoute.Name.Split(new char[1] { ' ' }, 2);
		Source = subRoute;
		Number = $"№{subRoute.Number}{subRoute.Letter}";
		Name = ((array.Length > 1) ? array[1] : array[0]);
	}
}
