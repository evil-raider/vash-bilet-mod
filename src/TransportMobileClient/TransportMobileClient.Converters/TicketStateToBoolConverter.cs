using System;
using System.Globalization;
using TransportMobileClient.ViewModels;
using Xamarin.Forms;

namespace TransportMobileClient.Converters;

public class TicketStateToBoolConverter : IValueConverter
{
	public TicketStates True { get; set; }

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is TicketStates ticketStates)
		{
			return ticketStates == True;
		}
		return null;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
