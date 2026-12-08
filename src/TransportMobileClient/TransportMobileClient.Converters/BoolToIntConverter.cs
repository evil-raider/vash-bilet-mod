using System;
using System.Globalization;
using Xamarin.Forms;

namespace TransportMobileClient.Converters;

public class BoolToIntConverter : IValueConverter
{
	public int True { get; set; }

	public int False { get; set; }

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is bool)
		{
			return ((bool)value) ? True : False;
		}
		return null;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
