using System;

namespace TransportMobileClient.Utils;

public interface IDeviceTime
{
	DateTimeOffset Now();

	DateTimeOffset UtcNow();
}
