using System;
using System.Collections;
using System.Globalization;
using Xamarin.Forms;

namespace TransportMobileClient.Converters;

public class EmptyCollectionToVisibilityConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is ICollection collection)
		{
			return collection.Count == 0;
		}
		return null;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
