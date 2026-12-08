using System.Threading.Tasks;

namespace TransportMobileClient.Utils;

public interface ILauncher
{
	Task OpenAsync(string uri);

	Task<bool> TryOpenAsync(string uri);
}
