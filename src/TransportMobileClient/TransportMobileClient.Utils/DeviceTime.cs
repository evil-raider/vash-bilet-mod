using System;

namespace TransportMobileClient.Utils;

internal class DeviceTime : IDeviceTime
{
	public DateTimeOffset Now()
	{
		return DateTimeOffset.Now;
	}

	public DateTimeOffset UtcNow()
	{
		return DateTimeOffset.UtcNow;
	}
}
