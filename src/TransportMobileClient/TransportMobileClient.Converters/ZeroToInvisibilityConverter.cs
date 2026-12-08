using System;
using System.Globalization;
using Xamarin.Forms;

namespace TransportMobileClient.Converters;

public class ZeroToInvisibilityConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is decimal num)
		{
			return !(num == 0m);
		}
		if (value is int num2)
		{
			return num2 != 0;
		}
		return null;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
