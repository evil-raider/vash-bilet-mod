using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Server.Client;
using Server.Client.Models;
using TransportMobileClient.Storage;

namespace TransportMobileClient.ViewModels;

public class GetVehicleNumbersInteractor : InteractorBase
{
	private readonly IUserDataStorage _userData;

	private readonly SqliteRepository _rep;

	private readonly IServerClient _server;

	public GetVehicleNumbersInteractor(IUserDataStorage userData, SqliteRepository rep, IServerClient server)
	{
		_userData = userData;
		_rep = rep;
		_server = server;
	}

	public async Task<List<VehicleRowVM>> ForSameNameRoutes(IEnumerable<Route> sameNameRoutes)
	{
		List<VehicleRowVM> result = new List<VehicleRowVM>();
		string phoneNumber = await _userData.GetVerifiedPhoneNumber();
		int tariffsFileVer = await _rep.KeyValues.GetTariffsVersion();
		foreach (Route route in sameNameRoutes)
		{
			string[] vehicleNumbers = (await _server.GetVehicleNumbers(new WithCarrierStandardRequest
			{
				CarrierId = route.CarrierId,
				PhoneNumber = phoneNumber,
				TariffsFileVersion = tariffsFileVer,
				DeviceTime = DateTime.Now
			})).VehicleNumbers;
			if (vehicleNumbers != null)
			{
				result.AddRange(vehicleNumbers.Select((string x) => new VehicleRowVM(x, route)));
			}
		}
		return result.OrderBy((VehicleRowVM x) => x.Number).ToList();
	}
}
