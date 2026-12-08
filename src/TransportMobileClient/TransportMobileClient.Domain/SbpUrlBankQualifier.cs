using System.Threading.Tasks;
using TransportMobileClient.Storage;
using TransportMobileClient.Utils;

namespace TransportMobileClient.Domain;

public class SbpUrlBankQualifier
{
	private const string HttpsToReplace = "https";

	private readonly IUserDataStorage _userData;

	public SbpUrlBankQualifier(IUserDataStorage userData)
	{
		_userData = userData;
	}

	public async Task<string> Invoke(string url)
	{
		string text = await _userData.GetPreferredBankSchema();
		if (text.IsNullOrEmpty())
		{
			return url;
		}
		if (!url.StartsWith("https"))
		{
			return url;
		}
		return text + url.Remove(0, "https".Length);
	}
}
