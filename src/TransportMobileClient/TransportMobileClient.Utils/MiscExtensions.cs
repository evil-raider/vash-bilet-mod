using System;
using System.Globalization;

namespace TransportMobileClient.Utils;

public static class MiscExtensions
{
	public static bool IsNullOrEmpty(this string str)
	{
		return string.IsNullOrEmpty(str);
	}

	public static bool IsNotNullNorEmpty(this string str)
	{
		return !string.IsNullOrEmpty(str);
	}

	public static int ToIntOrDefault(this string str, int @default = 0)
	{
		if (!int.TryParse(str, out var result))
		{
			return @default;
		}
		return result;
	}

	public static decimal? ToDecimalOrNull(this string str)
	{
		if (!decimal.TryParse(str, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var result))
		{
			return null;
		}
		return result;
	}

	public static T GetValueOrThrow<T>(this T? nullable) where T : struct
	{
		return nullable ?? throw new InvalidOperationException("Nullable value is null");
	}

	public static string Formatted(this decimal amount)
	{
		return amount.ToString("0.00", CultureInfo.InvariantCulture);
	}

	public static int ToInt(this decimal d)
	{
		return decimal.ToInt32(d);
	}

	public static decimal KopeksToRubs(this int kopeks)
	{
		return (decimal)kopeks / 100m;
	}

	public static int RubsToKopeks(this decimal rubs)
	{
		return (rubs * 100m).ToInt();
	}
}
