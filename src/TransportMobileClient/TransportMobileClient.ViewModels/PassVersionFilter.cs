using System;
using System.Collections.Generic;
using System.Linq;
using TransportMobileClient.Storage;

namespace TransportMobileClient.ViewModels;

internal static class PassVersionFilter
{
	public static IEnumerable<Pass> Invoke(IEnumerable<Pass> passes, string appVersion)
	{
		return passes.Where((Pass x) => x.MinDevVer == null || ParseVersion(x.MinDevVer) <= ParseVersion(appVersion));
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
