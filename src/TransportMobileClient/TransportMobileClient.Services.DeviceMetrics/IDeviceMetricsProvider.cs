using Server.Client.Models;

namespace TransportMobileClient.Services.DeviceMetrics;

public interface IDeviceMetricsProvider
{
	DeviceData Get(string deviceId);
}
