using System.Windows.Input;
using Prism.Commands;
using Prism.Navigation;

namespace TransportMobileClient.ViewModels;

public class ErrorVM : ViewModelBase, IInitialize
{
	private readonly IApp _app;

	private string _errorText;

	public string ErrorText
	{
		get
		{
			return _errorText;
		}
		private set
		{
			SetProperty(ref _errorText, value, "ErrorText");
		}
	}

	public ICommand QuitCmd => new DelegateCommand(() =>
	{
		_app.Kill();
	});

	public ErrorVM(CommonServices commonServices, IApp app)
		: base(commonServices)
	{
		_app = app;
	}

	public void Initialize(INavigationParameters ps)
	{
		ErrorText = ps.GetValue<string>("ErrorText");
	}
}
