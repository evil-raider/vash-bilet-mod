using System;
using System.Runtime.CompilerServices;
using NLog;
using Xamarin.Essentials;

namespace TransportMobileClient.Utils;

/// <summary>Switchable verbose diagnostics (mod). Enabled from Settings; persisted in Preferences.</summary>
public static class Diag
{
	private const string PrefKey = "mod.diag.enabled";

	private static readonly ILogger Logger = Logs.Get("DIAG");

	private static bool? _enabled;

	public static bool Enabled
	{
		get
		{
			if (!_enabled.HasValue)
			{
				try
				{
					_enabled = Preferences.Get(PrefKey, false);
				}
				catch
				{
					_enabled = false;
				}
			}
			return _enabled.Value;
		}
		set
		{
			_enabled = value;
			try
			{
				Preferences.Set(PrefKey, value);
			}
			catch
			{
			}
			if (value)
			{
				Logger.Info("=== Verbose diagnostics ENABLED ===");
				Write("Device", DeviceInfo.Manufacturer + " " + DeviceInfo.Model + ", Android " + DeviceInfo.VersionString + ", app " + AppInfo.VersionString);
			}
			else
			{
				Logger.Info("=== Verbose diagnostics DISABLED ===");
			}
		}
	}

	public static void Write(string tag, string message, [CallerMemberName] string caller = "")
	{
		if (!Enabled)
		{
			return;
		}
		try
		{
			Logger.Debug($"[{tag}] t{Environment.CurrentManagedThreadId} {caller}: {message}");
		}
		catch
		{
		}
	}
}
