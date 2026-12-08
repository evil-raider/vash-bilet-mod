using Prism.Mvvm;
using Prism.Navigation;

namespace TransportMobileClient.ViewModels;

public class CheckVM : BindableBase, IInitialize
{
	private string _url;

	public string Url
	{
		get
		{
			return _url;
		}
		set
		{
			SetProperty(ref _url, value, "Url");
		}
	}

	public void Initialize(INavigationParameters parameters)
	{
		Url = parameters.GetValue<string>("Url");
	}
}
