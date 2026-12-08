using Prism.Mvvm;
using TransportMobileClient.Utils;

namespace TransportMobileClient.ViewModels;

public class LicenseVM : BindableBase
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

	public LicenseVM(IPdfUrlGenerator pdfUrlGenerator)
	{
		Url = pdfUrlGenerator.GetUrlFor("https://lk.litepass.ru/docs/offer_MP_VB.pdf");
	}
}
