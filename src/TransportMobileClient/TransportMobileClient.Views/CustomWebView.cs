using Xamarin.Forms;

namespace TransportMobileClient.Views;

public class CustomWebView : WebView
{
	public static readonly BindableProperty UriProperty = BindableProperty.Create("Uri", typeof(string), typeof(CustomWebView));

	public string Uri
	{
		get
		{
			return (string)GetValue(UriProperty);
		}
		set
		{
			SetValue(UriProperty, value);
		}
	}
}
