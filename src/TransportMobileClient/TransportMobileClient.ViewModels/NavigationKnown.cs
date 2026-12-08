namespace TransportMobileClient.ViewModels;

internal static class NavigationKnown
{
	public static class ErrorPageParams
	{
		public const string ErrorText = "ErrorText";
	}

	public static class PhoneVerificationPageParams
	{
		public const string PhoneNumber = "PhoneNumber";

		public const string IsLicenseRead = "IsLicenseRead";
	}

	public static class PaymentGatewayPageParams
	{
		public const string Url = "Url";
	}

	public static class TicketPageParams
	{
		public const string Data = "Data";
	}

	public static class CardIncrementPageParams
	{
		public const string Data = "Data";
	}

	public static class TicketQrCodePageParams
	{
		public const string Ticket = "Ticket";
	}

	public static class CheckPageParams
	{
		public const string Url = "Url";
	}

	public static class TicketListPageParams
	{
		public const string Phone = "Phone";
	}

	public static class MainPageParams
	{
		public const string ShowChooseRegion = "ShowChooseRegion";
	}

	public static class ActivePassSelectionPageParams
	{
		public const string SelectedActivePass = "SelectedActivePass";
	}

	public static class PayTypeSelectionPageParams
	{
		public const string CanBuyTicket = "CanBuyTicket";

		public const string SelectedActivePass = "PayTypeSelectionPageParams.SelectedActivePass";
	}

	public static class SubRouteManualSelectionPageParams
	{
		public const string SelectionType = "SelectionType";

		public const string SelectedPass = "SelectedPass";

		public const string SelectedSubRoute = "SelectedSubRoute";
	}

	public static class RouteManualSelectionPageParams
	{
		public const string Route = "Route";
	}

	public static class VehicleNumberSelectionPageParams
	{
		public const string RouteState = "RouteState";
	}

	public static class QrCodeScanningPageParams
	{
		public const string Params = "Params";

		public const string AwaitedQrCode = "AwaitedQrCode";
	}

	public static class InStopSelectionPageParams
	{
		public const string InStopSelectionCanceled = "InStopSelectionCanceled";
	}

	public static class OutStopSelectionPageParams
	{
		public const string InStop = "InStop";

		public const string Result = "OutStopSelectionPageParams.Result";
	}

	public const string DepositPage = "DepositPage";

	public const string RouteManualSelection = "RouteManualSelectionPage";

	public const string ErrorPage = "ErrorPage";

	public const string LicenseAgreement = "LicensePage";

	public const string MainPage = "MainPage";

	public const string MainMasterDetailPage = "MainMasterDetailPage";

	public const string NavigationPage = "AppNavigationPage";

	public const string PhoneVerificationPage = "PhoneVerificationPage";

	public const string TelegramPhoneVerificationPage = "TelegramPhoneVerificationPage";

	public const string TicketListPage = "TicketListPage";

	public const string ActivePassListPage = "ActivePassListPage";

	public const string ActivePassSelectionPage = "ActivePassSelectionPage";

	public const string PayTypeSelectionPage = "PayTypeSelectionPage";

	public const string SubRouteManualSelectionPage = "SubRouteManualSelectionPage";

	public const string PassesForBuyingPage = "PassesForBuyingPage";

	public const string ReplenishmentListPage = "ReplenishmentListPage";

	public const string SupportPage = "SupportPage";

	public const string AccountClosingPage = "AccountClosingPage";

	public const string AboutProblemPage = "AboutProblemPage";

	public const string TicketPage = "TicketPage";

	public const string TicketQrCodePage = "TicketQrCodePage";

	public const string CheckPage = "CheckPage";

	public const string TicketSymbolDemoPage = "TicketSymbolDemoPage";

	public const string VehicleManualSelectionPage = "VehicleManualSelectionPage";

	public const string SettingsPage = "SettingsPage";

	public const string QrCodeScanningPage = "QrCodeScanningPage";

	public const string InStopSelectionPage = "InStopSelectionPage";

	public const string OutStopSelectionPage = "OutStopSelectionPage";

	public const string CardReplenishment = "CardReplenishmentPage";

	public const string CardIncrementPageName = "CardIncrementPage";

	public static string NavigationRoot(string relativePagePath)
	{
		return "/AppNavigationPage/" + relativePagePath;
	}

	public static string MainRoot(string relativePagePath)
	{
		return "/MainMasterDetailPage/AppNavigationPage/" + relativePagePath;
	}
}
