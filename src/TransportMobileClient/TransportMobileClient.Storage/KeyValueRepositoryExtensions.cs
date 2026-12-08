using System.Threading.Tasks;

namespace TransportMobileClient.Storage;

public static class KeyValueRepositoryExtensions
{
	public static async Task<bool> AreTariffsLoaded(this KeyValueRepository rep)
	{
		return await rep.GetTariffsVersion() != -1;
	}
}
