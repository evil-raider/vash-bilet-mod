using System.Threading.Tasks;
using System.Windows.Input;
using Prism.Navigation;

namespace TransportMobileClient.ViewModels;

public class QrCodeScanningVM : ViewModelBase, IInitialize, IDestructible
{
	private TaskCompletionSource<string> _awaitedQrCode;

	private QrCodeScanningVmParams _ps;

	private string _topText;

	private string _bottomText;

	public string TopText
	{
		get
		{
			return _topText;
		}
		private set
		{
			SetProperty(ref _topText, value, "TopText");
		}
	}

	public string BottomText
	{
		get
		{
			return _bottomText;
		}
		private set
		{
			SetProperty(ref _bottomText, value, "BottomText");
		}
	}

	public ICommand QrCodeScannedCmd => new DelegateCommandAsync<string>(OnQrCodeScanned);

	public QrCodeScanningVM(CommonServices commonServices)
		: base(commonServices)
	{
	}

	public void Initialize(INavigationParameters parameters)
	{
		_awaitedQrCode = parameters.GetValue<TaskCompletionSource<string>>("AwaitedQrCode");
		_ps = parameters.GetValue<QrCodeScanningVmParams>("Params");
		TopText = _ps.TopText;
		BottomText = _ps.BottomText;
	}

	public void Destroy()
	{
		_awaitedQrCode.TrySetResult(null);
	}

	private async Task OnQrCodeScanned(string qrcode)
	{
		_awaitedQrCode.TrySetResult(qrcode);
		await Navigation.GoBackAsync();
	}
}
