using Xamarin.Forms;

namespace TransportMobileClient.Utils;

internal class MyDevice : IDevice
{
	public bool IsIosPlatform => Device.RuntimePlatform == "iOS";

	public bool IsAndroidPlatform => Device.RuntimePlatform == "Android";
}
