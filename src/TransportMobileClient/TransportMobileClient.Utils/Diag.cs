using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using NLog;
using Xamarin.Essentials;
using Xamarin.Forms;

namespace TransportMobileClient.Utils;

/// <summary>Switchable verbose diagnostics (mod). Enabled from Settings; persisted in Preferences.</summary>
public static class Diag
{
	private const string PrefKey = "mod.diag.enabled";

	private static readonly ILogger Logger = Logs.Get("DIAG");

	private static readonly ConditionalWeakTable<object, WeakReference<object>> NativeViews = new ConditionalWeakTable<object, WeakReference<object>>();

	private static bool? _enabled;

	private static int _warmupStartTick;

	public delegate string NativePreviewFormatterDelegate(object obj);

	public static NativePreviewFormatterDelegate NativePreviewFormatter { get; set; }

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

	public static bool IsEnabled() => Enabled;

	public static int Id(object obj) => obj == null ? 0 : RuntimeHelpers.GetHashCode(obj);

	public static string ObjTag(object obj)
	{
		if (obj == null)
		{
			return "null";
		}
		return $"{obj.GetType().Name}#{RuntimeHelpers.GetHashCode(obj):X}";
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

	public static void WriteNative(string tag, string message)
	{
		if (!Enabled)
		{
			return;
		}
		try
		{
			Logger.Debug($"[{tag}] t{Environment.CurrentManagedThreadId} {message}");
		}
		catch
		{
		}
	}

	public static void WriteObj(string tag, string message, object obj)
	{
		if (!Enabled)
		{
			return;
		}
		try
		{
			Logger.Debug($"[{tag}] t{Environment.CurrentManagedThreadId} {message} obj={ObjTag(obj)}");
		}
		catch
		{
		}
	}

	public static void WriteNativeEx(string tag, string context, string errorDetails)
	{
		if (!Enabled)
		{
			return;
		}
		try
		{
			Logger.Error($"[{tag}] t{Environment.CurrentManagedThreadId} {context}: {errorDetails}");
		}
		catch
		{
		}
	}

	public static void WriteNativeException(string tag, string context, Exception ex)
	{
		WriteNativeEx(tag, context, ex?.ToString() ?? "null");
	}

	public static void RegisterNativeView(object xfView, object nativeView)
	{
		if (xfView == null || nativeView == null)
		{
			return;
		}
		try
		{
			lock (NativeViews)
			{
				NativeViews.Remove(xfView);
				NativeViews.Add(xfView, new WeakReference<object>(nativeView));
			}
		}
		catch
		{
		}
	}

	public static string InspectNativePreview(object xfView)
	{
		if (!Enabled || xfView == null)
		{
			return "";
		}
		try
		{
			WeakReference<object> wr;
			lock (NativeViews)
			{
				if (!NativeViews.TryGetValue(xfView, out wr))
				{
					return "noNativeLink";
				}
			}
			if (wr == null || !wr.TryGetTarget(out object target) || target == null)
			{
				return "nativeGCd";
			}
			NativePreviewFormatterDelegate fmt = NativePreviewFormatter;
			if (fmt == null)
			{
				return "noFormatter(" + ObjTag(target) + ")";
			}
			return fmt(target) ?? "nullFmt";
		}
		catch (Exception ex)
		{
			return "inspectErr:" + ex.GetType().Name + ":" + ex.Message;
		}
	}

	public static string FormatNativePreviewState(
		object previewObj,
		bool disposed,
		bool paused,
		bool mini,
		bool hasCam,
		bool hasProvider,
		bool hasBoundUseCases,
		bool attached,
		int winVis,
		int vis,
		int w,
		int h,
		int pvW,
		int pvH,
		int pvChildren,
		string streamState,
		bool texAvail,
		int childW,
		int childH,
		object viewAct,
		string viewActState,
		object curAct,
		string curActState)
	{
		return $"native={ObjTag(previewObj)} disp={disposed} paused={paused} mini={mini} cam={hasCam} prov={hasProvider} bound={hasBoundUseCases} att={attached} winVis={winVis} vis={vis} sz={w}x{h} pv={pvW}x{pvH} pvCh={pvChildren} stream={streamState ?? "null"} ch0={childW}x{childH}(texAvail={texAvail}) viewAct={ObjTag(viewAct)}[{viewActState ?? "?"}] curAct={ObjTag(curAct)}[{curActState ?? "?"}]";
	}

	public static void WarmupStart()
	{
		_warmupStartTick = Environment.TickCount;
		if (Enabled)
		{
			WriteNative("Warmup", "ProcessCameraProvider.GetInstance started");
		}
	}

	public static void WarmupEnd(bool hasBack, bool hasFront, string errorDetails)
	{
		if (!Enabled)
		{
			return;
		}
		int elapsed = Environment.TickCount - _warmupStartTick;
		if (!string.IsNullOrEmpty(errorDetails))
		{
			WriteNativeEx("Warmup", $"Warmup failed after {elapsed}ms", errorDetails);
		}
		else
		{
			WriteNative("Warmup", $"Warmup ready elapsed={elapsed}ms back={hasBack} front={hasFront}");
		}
	}

	public static string NavStack()
	{
		if (!Enabled)
		{
			return "";
		}
		try
		{
			Page main = Application.Current?.MainPage;
			if (main == null)
			{
				return "MainPage=null";
			}
			List<string> parts = new List<string>();
			if (main is FlyoutPage fp)
			{
				parts.Add($"Flyout(presented={fp.IsPresented})");
				parts.Add(FormatNavContainer(fp.Detail));
			}
			else if (main is MasterDetailPage mdp)
			{
				parts.Add($"MDP(presented={mdp.IsPresented})");
				parts.Add(FormatNavContainer(mdp.Detail));
			}
			else
			{
				parts.Add(FormatNavContainer(main));
			}
			return string.Join(" | ", parts);
		}
		catch (Exception ex)
		{
			return "navErr:" + ex.Message;
		}
	}

	public static bool IsMainPageCurrent()
	{
		try
		{
			Page main = Application.Current?.MainPage;
			if (main == null)
			{
				return false;
			}
			if (main.Navigation?.ModalStack?.Count > 0)
			{
				return false;
			}
			if (main is FlyoutPage fp)
			{
				main = fp.Detail;
			}
			else if (main is MasterDetailPage mdp)
			{
				main = mdp.Detail;
			}
			if (main is NavigationPage np)
			{
				if (np.Navigation?.ModalStack?.Count > 0)
				{
					return false;
				}
				var stack = np.Navigation?.NavigationStack;
				Page top = (stack != null && stack.Count > 0) ? stack[stack.Count - 1] : np.CurrentPage;
				return top != null && top.GetType().Name == "MainPage";
			}
			if (main?.Navigation?.ModalStack?.Count > 0)
			{
				return false;
			}
			return main != null && main.GetType().Name == "MainPage";
		}
		catch
		{
			return true;
		}
	}

	private static string FormatNavContainer(Page p)
	{
		if (p == null)
		{
			return "null";
		}
		if (p is NavigationPage np)
		{
			string stack = string.Join("/", np.Navigation.NavigationStack.Select(ObjTag));
			string modals = np.Navigation.ModalStack.Count > 0
				? " modals=[" + string.Join(",", np.Navigation.ModalStack.Select(ObjTag)) + "]"
				: "";
			return $"Nav[{stack}] cur={ObjTag(np.CurrentPage)}{modals}";
		}
		string m2 = p.Navigation?.ModalStack?.Count > 0
			? " modals=[" + string.Join(",", p.Navigation.ModalStack.Select(ObjTag)) + "]"
			: "";
		return ObjTag(p) + m2;
	}
}

