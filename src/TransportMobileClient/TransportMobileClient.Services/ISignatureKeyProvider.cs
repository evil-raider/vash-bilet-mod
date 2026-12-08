using System.Threading.Tasks;

namespace TransportMobileClient.Services;

public interface ISignatureKeyProvider
{
	Task<string> GetSignatureKey();
}
