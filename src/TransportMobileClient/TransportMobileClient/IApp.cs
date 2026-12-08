using System;

namespace TransportMobileClient;

public interface IApp
{
	string VersionName { get; }

	string VersionCode { get; }

	Version Version { get; }

	void Kill();
}
