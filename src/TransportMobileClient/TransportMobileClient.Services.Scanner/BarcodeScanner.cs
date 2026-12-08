using System.Collections.Generic;
using System.Threading.Tasks;
using NLog;
using Prism.Navigation;
using TransportMobileClient.Utils;
using TransportMobileClient.ViewModels;
using Xamarin.Essentials;
using ZXing;
using ZXing.Mobile;

namespace TransportMobileClient.Services.Scanner;

public class BarcodeScanner : IBarcodeScanner
{
	private static readonly ILogger Log = Logs.Get<BarcodeScanner>();

	private readonly ISoundService _sound;

	private readonly IAppDialogService _dialog;

	private readonly IDevice _device;

	private readonly INavigationService _navigation;

	public BarcodeScanner(ISoundService sound, IAppDialogService dialog, IDevice device, INavigationService navigation)
	{
		_sound = sound;
		_dialog = dialog;
		_device = device;
		_navigation = navigation;
	}

	public async Task<string> ScanQR()
	{
		PermissionStatus permissionStatus = await Permissions.CheckStatusAsync<Permissions.Camera>();
		if (permissionStatus != PermissionStatus.Granted)
		{
			permissionStatus = await Permissions.RequestAsync<Permissions.Camera>();
		}
		if (permissionStatus == PermissionStatus.Granted)
		{
			return await ShowScanner();
		}
		Log.Debug($"Camera permission status is {permissionStatus}");
		await _dialog.ShowError("Для сканирования QR-кода необходимо разрешить приложению доступ к камере");
		return null;
	}

	private async Task<string> ShowScanner()
	{
		return (!_device.IsAndroidPlatform) ? (await ShowZXingScanner()) : (await ShowAndroidScanner());
	}

	private async Task<string> ShowZXingScanner()
	{
		MobileBarcodeScanner mobileBarcodeScanner = new MobileBarcodeScanner
		{
			FlashButtonText = "Фонарик",
			CancelButtonText = "Назад",
			TopText = "Поднесите телефон к описанию маршрута",
			BottomText = "Отсканируйте QR-код маршрута"
		};
		MobileBarcodeScanningOptions options = new MobileBarcodeScanningOptions
		{
			PossibleFormats = new List<BarcodeFormat> { BarcodeFormat.QR_CODE },
			TryHarder = true
		};
		Result result = await mobileBarcodeScanner.Scan(options);
		if (result == null)
		{
			return null;
		}
		if (!string.IsNullOrEmpty(result.Text))
		{
			await _sound.Beep();
		}
		return result.Text;
	}

	private Task<string> ShowAndroidScanner()
	{
		return _navigation.ShowQrScanning(new QrCodeScanningVmParams
		{
			TopText = "Поднесите телефон к описанию маршрута",
			BottomText = "Отсканируйте QR-код маршрута"
		});
	}
}
