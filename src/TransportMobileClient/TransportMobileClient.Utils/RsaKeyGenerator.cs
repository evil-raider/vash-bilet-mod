using System.Security.Cryptography;
using System.Threading.Tasks;

namespace TransportMobileClient.Utils;

internal class RsaKeyGenerator : IRsaKeyGenerator
{
	public Task<(string PublicKey, string PrivateKey)> Generate()
	{
		return Task.Run(() =>
		{
			using RSA rSA = RSA.Create();
			rSA.KeySize = 2048;
			string item = rSA.ToXmlString(includePrivateParameters: false);
			string item2 = rSA.ToXmlString(includePrivateParameters: true);
			return (pub: item, priv: item2);
		});
	}
}
