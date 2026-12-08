using System;
using System.Globalization;
using TransportMobileClient.ViewModels;
using Xamarin.Forms;

namespace TransportMobileClient.Converters;

public class TicketStateToTextConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is TicketStates)
		{
			return (TicketStates)value switch
			{
				TicketStates.Unsent => (object)"Билет оформляется", 
				TicketStates.CancellationRequested => "Билет отменяется", 
				TicketStates.Cancelled => "Билет отменен", 
				TicketStates.Confirmed => "Билет действует", 
				TicketStates.ConfirmedButOld => "Оформлен", 
				_ => default(Color), 
			};
		}
		return null;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
