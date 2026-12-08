using System;
using System.Collections.Generic;
using System.Linq;
using TransportMobileClient.Utils;
using Xamarin.Forms;

namespace TransportMobileClient.ViewModels;

internal static class TicketSymbolNameToColorMap
{
	private static readonly Dictionary<string, Color> NameToColorMap = new Dictionary<string, Color>(StringComparer.InvariantCultureIgnoreCase)
	{
		["orange"] = Color.FromHex("FF6600"),
		["yellow"] = Color.FromHex("FFFF00"),
		["green"] = Color.FromHex("00FF00"),
		["cyan"] = Color.FromHex("00FFFF"),
		["blue"] = Color.FromHex("0000FF"),
		["purple"] = Color.FromHex("9900CC"),
		["brown"] = Color.FromHex("663333")
	};

	public static Color GetOrDefault(string colorName, Color defaultColor)
	{
		if (colorName.IsNullOrEmpty())
		{
			return defaultColor;
		}
		if (!NameToColorMap.TryGetValue(colorName, out var value))
		{
			return defaultColor;
		}
		return value;
	}

	public static string[] GetAllNames()
	{
		return NameToColorMap.Keys.ToArray();
	}
}
