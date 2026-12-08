using TransportMobileClient.Services.QRCode;
using TransportMobileClient.Storage;

namespace TransportMobileClient.ViewModels;

public class ViewModelState
{
	public record Main
	{
		public RouteState RouteState { get; set; } = new RouteState(null, null, null);

		public Route Route => RouteState.Route;

		public RouteQr RouteQr => RouteState.RouteQr;

		public RouteZone RouteZone => RouteState.Zone;
	}

	public record PhoneVerification
	{
		public string PhoneNumber { get; set; }

		public string Code { get; set; }

		public bool IsLicenseRead { get; set; }

		public bool IsCodeRequested { get; set; }
	}

	public record TelegramPhoneVerification
	{
		public string PhoneNumber { get; set; }

		public bool IsLicenseRead { get; set; }
	}

	public Main MainVM { get; private set; } = new Main();

	public PhoneVerification PhoneVerificationVM { get; private set; } = new PhoneVerification();

	public TelegramPhoneVerification TelegramPhoneVerificationVM { get; private set; } = new TelegramPhoneVerification();

	public void ResetMain()
	{
		MainVM = new Main();
	}

	public void ResetPhoneVerification()
	{
		PhoneVerificationVM = new PhoneVerification();
	}

	public void ResetTelegramPhoneVerification()
	{
		TelegramPhoneVerificationVM = new TelegramPhoneVerification();
	}
}
