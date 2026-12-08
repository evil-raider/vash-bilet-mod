using System.Threading.Tasks;

namespace TransportMobileClient.Utils;

public interface IRsaKeyGenerator
{
	Task<(string PublicKey, string PrivateKey)> Generate();
}
