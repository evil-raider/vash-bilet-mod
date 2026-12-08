using Server.Client.Models;
using Xamarin.Essentials;

namespace TransportMobileClient.Services.DeviceMetrics;

public class DeviceMetricsProvider : IDeviceMetricsProvider
{
	private readonly DeviceData _deviceData;

	public DeviceMetricsProvider()
	{
		_deviceData = new DeviceData
		{
			OSVersion = DeviceInfo.Platform.ToString() + " " + DeviceInfo.VersionString,
			ScreenResolution = DeviceDisplay.MainDisplayInfo.Width + "x" + DeviceDisplay.MainDisplayInfo.Height,
			SoftwareVersion = AppInfo.VersionString + "." + AppInfo.BuildString,
			ModelName = DeviceInfo.Manufacturer + " " + DeviceInfo.Model
		};
	}

	public DeviceData Get(string deviceId)
	{
		return new DeviceData
		{
			OSVersion = _deviceData.OSVersion,
			ScreenResolution = _deviceData.ScreenResolution,
			SoftwareVersion = _deviceData.SoftwareVersion,
			ModelName = _deviceData.ModelName,
			DeviceId = deviceId
		};
	}
}
