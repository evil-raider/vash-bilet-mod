using System;
using System.Security.Cryptography;
using System.Threading.Tasks;
using Server.Client;

namespace TransportMobileClient.Services;

public class SignService : ISignService
{
	private readonly ISignatureKeyProvider _signatureKeyProvider;

	public SignService(ISignatureKeyProvider signatureKeyProvider)
	{
		_signatureKeyProvider = signatureKeyProvider;
	}

	public async Task<string> CalculateSignature(byte[] data)
	{
		using RSA rsa = RSA.Create();
		string text = await _signatureKeyProvider.GetSignatureKey();
		if (text == null)
		{
			throw new SignatureKeyIsNullException();
		}
		rsa.FromXmlString(text);
		return Convert.ToBase64String(rsa.SignData(data, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1));
	}
}
