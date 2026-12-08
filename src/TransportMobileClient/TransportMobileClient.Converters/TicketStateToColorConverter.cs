using System;
using System.Globalization;
using TransportMobileClient.ViewModels;
using Xamarin.Forms;

namespace TransportMobileClient.Converters;

public class TicketStateToColorConverter : IValueConverter
{
	public Color Unsent { get; set; }

	public Color CancellationRequested { get; set; }

	public Color Cancelled { get; set; }

	public Color Confirmed { get; set; }

	public Color ConfirmedButOld { get; set; }

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is TicketStates)
		{
			return (TicketStates)value switch
			{
				TicketStates.Unsent => (object)Unsent, 
				TicketStates.CancellationRequested => CancellationRequested, 
				TicketStates.Cancelled => Cancelled, 
				TicketStates.Confirmed => Confirmed, 
				TicketStates.ConfirmedButOld => ConfirmedButOld, 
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
