using System;
using NLog;

namespace TransportMobileClient.Utils;

public static class Logs
{
	public static ILogger Get<T>()
	{
		return Get(typeof(T));
	}

	public static ILogger Get(Type loggingType)
	{
		return Get(loggingType.FullName);
	}

	public static ILogger Get(string name)
	{
		return LogManager.GetLogger(name);
	}
}
