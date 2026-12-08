using System.Threading.Tasks;
using TransportMobileClient.Storage;

namespace TransportMobileClient.ViewModels.Main;

public interface IPassForBuyingSelector
{
	Task<Pass> Invoke(int routeId);
}
