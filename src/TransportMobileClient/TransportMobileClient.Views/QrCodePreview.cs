using System.Windows.Input;
using Xamarin.Forms;

namespace TransportMobileClient.Views;

public class QrCodePreview : View
{
	public static readonly BindableProperty QrCodeScannedCommandProperty = BindableProperty.Create("QrCodeScannedCommand", typeof(ICommand), typeof(QrCodePreview));

	public static readonly BindableProperty TopTextProperty = BindableProperty.Create("TopText", typeof(string), typeof(QrCodePreview));

	public static readonly BindableProperty BottomTextProperty = BindableProperty.Create("BottomText", typeof(string), typeof(QrCodePreview));

	public ICommand QrCodeScannedCommand
	{
		get
		{
			return (ICommand)GetValue(QrCodeScannedCommandProperty);
		}
		set
		{
			SetValue(QrCodeScannedCommandProperty, value);
		}
	}

	public Command OnBarcodeScanned => new Command((object p) =>
	{
		Execute(QrCodeScannedCommand, p);
	});

	public string TopText
	{
		get
		{
			return (string)GetValue(TopTextProperty);
		}
		set
		{
			SetValue(TopTextProperty, value);
		}
	}

	public string BottomText
	{
		get
		{
			return (string)GetValue(BottomTextProperty);
		}
		set
		{
			SetValue(BottomTextProperty, value);
		}
	}

	private static void Execute(ICommand command, object parameter)
	{
		if (command != null && command.CanExecute(parameter))
		{
			command.Execute(parameter);
		}
	}
}
