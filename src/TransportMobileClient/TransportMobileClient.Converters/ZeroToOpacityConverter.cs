using System;
using System.Globalization;
using Xamarin.Forms;

namespace TransportMobileClient.Converters;

public class ZeroToOpacityConverter : IValueConverter
{
	public int Zero { get; set; }

	public int NonZero { get; set; } = 100;

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is decimal num)
		{
			return (num == 0m) ? Zero : NonZero;
		}
		if (value is int)
		{
			return ((int)value == 0) ? Zero : NonZero;
		}
		return null;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
