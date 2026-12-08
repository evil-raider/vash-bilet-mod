using System;
using System.Collections.Generic;
using System.Linq;
using TransportMobileClient.Utils;

namespace TransportMobileClient.ViewModels;

internal static class TicketSymbolNameToRepresentationMap
{
	private static readonly Dictionary<string, (string, bool)> NameToRepresentationMap = new Dictionary<string, (string, bool)>(StringComparer.InvariantCultureIgnoreCase)
	{
		["angle-double-right"] = ("\uf101", true),
		["bicycle"] = ("\uf206", true),
		["bolt"] = ("\uf0e7", true),
		["bus"] = ("\uf207", true),
		["carrot"] = ("\uf787", true),
		["cat"] = ("\uf6be", true),
		["child"] = ("\uf1ae", true),
		["circle"] = ("\uf111", false),
		["cloud-sun"] = ("\uf6c4", true),
		["coffee"] = ("\uf0f4", true),
		["crown"] = ("\uf521", true),
		["dove"] = ("\uf4ba", true),
		["flag"] = ("\uf024", true),
		["grin"] = ("\uf580", true),
		["guitar"] = ("\uf7a6", true),
		["hand-peace"] = ("\uf25b", true),
		["heart"] = ("\uf004", true),
		["paw"] = ("\uf1b0", true),
		["plane"] = ("\uf072", true),
		["seedling"] = ("\uf4d8", true),
		["star"] = ("\uf005", true),
		["swimmer"] = ("\uf5c4", true),
		["thumbs-up"] = ("\uf164", true),
		["square"] = ("\uf0c8", false),
		["barcode"] = ("\uf02a", true)
	};

	public static (string, bool) GetOrDefault(string symbolName, (string, bool) defaultRepresentation)
	{
		if (symbolName.IsNullOrEmpty())
		{
			return defaultRepresentation;
		}
		if (!NameToRepresentationMap.TryGetValue(symbolName, out var value))
		{
			return defaultRepresentation;
		}
		return value;
	}

	public static string[] GetAllNames()
	{
		return NameToRepresentationMap.Keys.ToArray();
	}
}
