using System.Threading.Tasks;
using Prism.Mvvm;

namespace TransportMobileClient.ViewModels;

public class BusyVM : BindableBase, IBusyVM
{
	private bool _yes;

	private string _text;

	private bool _isShown;

	public bool Yes
	{
		get
		{
			return _yes;
		}
		set
		{
			SetProperty(ref _yes, value, "Yes");
		}
	}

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

	public bool IsShown
	{
		get
		{
			return _isShown;
		}
		private set
		{
			SetProperty(ref _isShown, value, "IsShown");
		}
	}

	public Task Show(string text)
	{
		Text = text;
		Yes = true;
		IsShown = true;
		return Task.CompletedTask;
	}

	public Task Hide()
	{
		if (Yes)
		{
			Yes = false;
			IsShown = false;
		}
		return Task.CompletedTask;
	}
}
