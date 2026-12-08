using Prism.Ioc;
using TransportMobileClient.Features.CardReplenishment;
using TransportMobileClient.Features.Registration.PhoneVerification;
using TransportMobileClient.Features.Registration.TelegramPhoneVerification;
using TransportMobileClient.Features.StopSelection;
using TransportMobileClient.ViewModels;
using TransportMobileClient.ViewModels.Main;
using TransportMobileClient.Views;

namespace TransportMobileClient;

internal static class NavigationConfig
{
	public static void RegisterForNavigation(this IContainerRegistry ioc)
	{
		ioc.RegisterForNavigation<DepositPage, DepositVM>();
		ioc.RegisterForNavigation<ErrorPage, ErrorVM>();
		ioc.RegisterForNavigation<IndicatorPopup, IndicatorPopupVM>();
		ioc.RegisterForNavigation<LicensePage, LicenseVM>();
		ioc.RegisterForNavigation<MainMasterDetailPage, MainMasterDetailVM>();
		ioc.RegisterForNavigation<MainPage, MainVM>();
		ioc.RegisterForNavigation<AppNavigationPage>();
		ioc.RegisterForNavigation<PhoneVerificationPage, PhoneVerificationVM>();
		ioc.RegisterForNavigation<TelegramPhoneVerificationPage, TelegramPhoneVerificationVM>();
		ioc.RegisterForNavigation<TicketListPage, TicketListVM>();
		ioc.RegisterForNavigation<TicketPage, TicketVM>();
		ioc.RegisterForNavigation<TicketQrCodePage, TicketQrCodeVM>();
		ioc.RegisterForNavigation<TicketSymbolDemoPage, TicketSymbolDemoVM>();
		ioc.RegisterForNavigation<CheckPage, CheckVM>();
		ioc.RegisterForNavigation<AboutProblemPage, AboutProblemVM>();
		ioc.RegisterForNavigation<SupportPage, SupportVM>();
		ioc.RegisterForNavigation<RouteManualSelectionPage, RouteManualSelectionVM>();
		ioc.RegisterForNavigation<VehicleManualSelectionPage, VehicleManualSelectionVM>();
		ioc.RegisterForNavigation<SettingsPage, SettingsVM>();
		ioc.RegisterForNavigation<ReplenishmentListPage, ReplenishmentListVM>();
		ioc.RegisterForNavigation<ActivePassListPage, ActivePassListVM>();
		ioc.RegisterForNavigation<PassesForBuyingPage, PassesForBuyingVM>();
		ioc.RegisterForNavigation<AccountClosingPage, AccountClosingVM>();
		ioc.RegisterForNavigation<QrCodeScanningPage, QrCodeScanningVM>();
		ioc.RegisterForNavigation<ActivePassSelectionPage, ActivePassSelectionVM>();
		ioc.RegisterForNavigation<SubRouteManualSelectionPage, SubRouteManualSelectionVM>();
		ioc.RegisterForNavigation<PayTypeSelectionPage, PayTypeSelectionVM>();
		ioc.RegisterForNavigation<InStopSelectionPage, InStopSelectionVM>();
		ioc.RegisterForNavigation<OutStopSelectionPage, OutStopSelectionVM>();
		ioc.RegisterForNavigation<CardReplenishmentPage, CardReplenishmentVM>();
		ioc.RegisterForNavigation<CardIncrementPage, CardIncrementVM>();
	}
}
