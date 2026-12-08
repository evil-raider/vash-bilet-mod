using System;
using System.Globalization;
using Xamarin.Forms;

namespace TransportMobileClient.Converters;

public class PhoneToPhoneWithSpacesConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is string text)
		{
			if (text.Length != 12)
			{
				return text;
			}
			string text2 = text.Substring(0, 2);
			string text3 = text.Substring(2, 3);
			string text4 = text.Substring(5, 3);
			string text5 = text.Substring(8, 2);
			string text6 = text.Substring(10, 2);
			return text2 + " " + text3 + " " + text4 + " " + text5 + " " + text6;
		}
		return null;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
