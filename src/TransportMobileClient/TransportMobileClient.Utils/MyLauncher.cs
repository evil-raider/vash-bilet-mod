using System.Threading.Tasks;
using NLog;
using Xamarin.Essentials;

namespace TransportMobileClient.Utils;

internal class MyLauncher : ILauncher
{
	private static readonly ILogger Log = Logs.Get<MyLauncher>();

	public async Task OpenAsync(string uri)
	{
		if (!(await Launcher.CanOpenAsync(uri)))
		{
			Log.Warn("CanOpenAsync(): false, url=" + uri);
		}
		await Launcher.OpenAsync(uri);
	}

	public Task<bool> TryOpenAsync(string uri)
	{
		return Launcher.TryOpenAsync(uri);
	}
}
