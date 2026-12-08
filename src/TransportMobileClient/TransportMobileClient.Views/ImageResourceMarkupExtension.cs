using System;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace TransportMobileClient.Views;

[ContentProperty("Source")]
public class ImageResourceMarkupExtension : IMarkupExtension<ImageSource>, IMarkupExtension
{
	public string Source { get; set; }

	public ImageSource ProvideValue(IServiceProvider serviceProvider)
	{
		if (Source != null)
		{
			return ImageSource.FromResource(Source);
		}
		return null;
	}

	object IMarkupExtension.ProvideValue(IServiceProvider serviceProvider)
	{
		return ProvideValue(serviceProvider);
	}
}
