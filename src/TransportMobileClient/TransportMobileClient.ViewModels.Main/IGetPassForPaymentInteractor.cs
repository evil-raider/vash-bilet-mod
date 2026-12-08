using System.Threading.Tasks;

namespace TransportMobileClient.ViewModels.Main;

public interface IGetPassForPaymentInteractor
{
	Task<PassForPaymentSearchResult> Run(int routeId);
}
