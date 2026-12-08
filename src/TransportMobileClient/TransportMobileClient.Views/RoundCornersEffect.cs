using System.Linq;
using Xamarin.Forms;

namespace TransportMobileClient.Views;

public class RoundCornersEffect : RoutingEffect
{
	public static readonly BindableProperty CornerRadiusProperty = BindableProperty.CreateAttached("CornerRadius", typeof(int), typeof(RoundCornersEffect), 0, BindingMode.OneWay, null, OnCornerRadiusChanged);

	public RoundCornersEffect()
		: base("TransportMobileClient.RoundCornersEffect")
	{
	}

	public static int GetCornerRadius(BindableObject view)
	{
		return (int)view.GetValue(CornerRadiusProperty);
	}

	public static void SetCornerRadius(BindableObject view, int value)
	{
		view.SetValue(CornerRadiusProperty, value);
	}

	private static void OnCornerRadiusChanged(BindableObject bindable, object oldValue, object newValue)
	{
		if (bindable is View view)
		{
			int num = (int)newValue;
			RoundCornersEffect roundCornersEffect = view.Effects.OfType<RoundCornersEffect>().FirstOrDefault();
			if (num > 0 && roundCornersEffect == null)
			{
				view.Effects.Add(new RoundCornersEffect());
			}
			if (num == 0 && roundCornersEffect != null)
			{
				view.Effects.Remove(roundCornersEffect);
			}
		}
	}
}
