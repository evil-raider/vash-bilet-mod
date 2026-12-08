namespace TransportMobileClient.Utils;

public interface IDevice
{
	bool IsIosPlatform { get; }

	bool IsAndroidPlatform { get; }
}
