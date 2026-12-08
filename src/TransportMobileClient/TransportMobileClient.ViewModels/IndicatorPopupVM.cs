using Prism.Mvvm;
using Prism.Navigation;

namespace TransportMobileClient.ViewModels;

public class IndicatorPopupVM : BindableBase, IInitialize
{
	private string _text = "Загрузка...";

	public string Text
	{
		get
		{
			return _text;
		}
		set
		{
			SetProperty(ref _text, value, "Text");
		}
	}

	public void Initialize(INavigationParameters parameters)
	{
	}
}
