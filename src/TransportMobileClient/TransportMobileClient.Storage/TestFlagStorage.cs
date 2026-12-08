using System.Threading.Tasks;
using Server.Client;
using Xamarin.Essentials;

namespace TransportMobileClient.Storage;

public class TestFlagStorage : ITestFlagStorage
{
	private const string TestModeKey = "User.TestMode";

	public async Task<bool> IsTestMode()
	{
		return await SecureStorage.GetAsync("User.TestMode") == "1";
	}

	public async Task SetTestMode(bool value)
	{
		await SecureStorage.SetAsync("User.TestMode", value ? "1" : "0");
	}
}
