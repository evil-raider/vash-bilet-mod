using System;
using System.Collections.Generic;
using System.Linq;

namespace TransportMobileClient.Storage;

internal static class RouteVersionFilter
{
	public static IEnumerable<Route> FilterSupported(this IEnumerable<Route> routes, Version appVersion)
	{
		return routes.Where((Route r) => r.IsSupported(appVersion));
	}

	public static bool IsSupported(this Route r, Version appVersion)
	{
		if (r.MinDevVer != null)
		{
			return appVersion >= ParseVersion(r.MinDevVer);
		}
		return true;
	}

	private static Version ParseVersion(string versionStr)
	{
		if (!Version.TryParse(versionStr, out var result))
		{
			return new Version(0, 0, 0);
		}
		return result;
	}
}
