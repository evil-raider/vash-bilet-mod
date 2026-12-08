using System.Collections.Generic;
using System.Linq;
using TransportMobileClient.Storage;

namespace TransportMobileClient.ViewModels;

public class RouteRowVM
{
	public List<Route> SameNameRoutes { get; }

	public string Number { get; set; }

	public string Name { get; set; }

	public RouteRowVM(List<Route> sameNameRoutes)
	{
		Route route = sameNameRoutes.First();
		string text = $"№{route.Number}{route.Letter}";
		string text2 = text + " ";
		SameNameRoutes = sameNameRoutes;
		Number = text;
		Name = (route.Name.StartsWith(text2) ? route.Name.Remove(0, text2.Length) : route.Name);
	}
}
