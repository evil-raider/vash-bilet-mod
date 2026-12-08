using System.Linq;
using System.Threading.Tasks;

namespace TransportMobileClient.Storage;

internal static class PassRepositoryExtensions
{
	public static async Task<string> GetOrgNameForBuyingPassWithoutSelectedRoute(this PassRepository rep, int buyingPassId)
	{
		return (await rep.AllowedRoutes(buyingPassId)).FirstOrDefault()?.CarrierName;
	}
}
