using System.Collections.Generic;
using System.Runtime.ExceptionServices;
using System.Threading.Tasks;
using Prism.Navigation;
using Prism.Services;
using TransportMobileClient.Features.CardReplenishment;
using TransportMobileClient.Storage;
using TransportMobileClient.Utils;

namespace TransportMobileClient.ViewModels;

internal static class NavigationExtensions
{
	private static IDevice _device = new MyDevice();

	public static void SetDeviceForTests(IDevice device)
	{
		_device = device;
	}

	public static Task<bool> ShowYesNo(this IPageDialogService dlg, string message)
	{
		return dlg.DisplayAlertAsync("Подтверждение", message, "Да", "Нет");
	}

	public static async Task GoBackAndThrowOnError(this INavigationService nav)
	{
		CheckResult(await nav.GoBackAsync());
	}

	public static async Task ShowRouteManualSelection(this INavigationService nav)
	{
		CheckResult(await nav.NavigateAsync("RouteManualSelectionPage"));
	}

	public static async Task ShowVehicleNumberSelection(this INavigationService nav, List<Route> sameNameRoutes)
	{
		CheckResult(await nav.NavigateAsync("VehicleManualSelectionPage", ("Route", sameNameRoutes)));
	}

	public static async Task ShowMainWithSelectedRoute(this INavigationService nav, RouteState routeState)
	{
		CheckResult(await nav.NavigateAsync(NavigationKnown.MainRoot("MainPage"), ("RouteState", routeState)));
	}

	public static async Task ShowMainWithSelectedSubRoute(this INavigationService nav, SubRouteManualSelectionType selectionType, ActivePass selectedPass, Route selectedSubRoute)
	{
		CheckResult(await nav.NavigateAsync(NavigationKnown.MainRoot("MainPage"), ("SelectionType", selectionType), ("SelectedPass", selectedPass), ("SelectedSubRoute", selectedSubRoute)));
	}

	public static async Task ShowDeposit(this INavigationService nav, int regionCode, decimal commission)
	{
		NavigationParameters parameters = new NavigationParameters
		{
			{ "Region", regionCode },
			{ "Commission", commission }
		};
		CheckResult(await nav.NavigateAsync("DepositPage", parameters));
	}

	public static async Task ShowLicense(this INavigationService nav)
	{
		CheckResult(await nav.NavigateAsync("LicensePage"));
	}

	public static async Task ShowTicket(this INavigationService nav, Ticket ticket, TicketVmActionOnConfirmation onConfirmationAction)
	{
		TicketVmData value = new TicketVmData(ticket, onConfirmationAction);
		NavigationParameters parameters = new NavigationParameters { { "Data", value } };
		CheckResult(await nav.NavigateAsync("TicketPage", parameters));
	}

	public static async Task ShowCardIncrement(this INavigationService nav, CardIncrement increment, TicketVmActionOnConfirmation onConfirmationAction)
	{
		CardIncrementVmData value = new CardIncrementVmData(increment, onConfirmationAction);
		NavigationParameters parameters = new NavigationParameters { { "Data", value } };
		CheckResult(await nav.NavigateAsync(NavigationKnown.MainRoot("MainPage/CardIncrementPage"), parameters));
	}

	public static async Task ShowCardIncrementNextInStack(this INavigationService nav, CardIncrement increment, TicketVmActionOnConfirmation onConfirmationAction, bool fromMenu)
	{
		CardIncrementVmData value = new CardIncrementVmData(increment, onConfirmationAction);
		NavigationParameters parameters = new NavigationParameters { { "Data", value } };
		string name = (fromMenu ? "AppNavigationPage/MainPage/CardIncrementPage" : "CardIncrementPage");
		CheckResult(await nav.NavigateAsync(name, parameters));
	}

	public static async Task ShowTicketCheck(this INavigationService nav, string url)
	{
		CheckResult(await nav.NavigateAsync("CheckPage", ("Url", url)));
	}

	public static async Task ShowTicketSymbolDemo(this INavigationService nav)
	{
		bool animated = !_device.IsIosPlatform;
		CheckResult(await INavigationServiceExtensions.NavigateAsync(nav, "AppNavigationPage/MainPage/TicketSymbolDemoPage", null, null, animated));
	}

	public static async Task ShowTicketQrCode(this INavigationService nav, Ticket ticket)
	{
		NavigationParameters parameters = new NavigationParameters { { "Ticket", ticket } };
		CheckResult(await nav.NavigateAsync("TicketQrCodePage", parameters));
	}

	public static async Task ShowTickets(this INavigationService nav, string phone)
	{
		NavigationParameters parameters = new NavigationParameters { { "Phone", phone } };
		bool animated = !_device.IsIosPlatform;
		CheckResult(await INavigationServiceExtensions.NavigateAsync(nav, "AppNavigationPage/MainPage/TicketListPage", parameters, null, animated));
	}

	public static async Task ShowTicketsListNotTop(this INavigationService nav, string phone)
	{
		NavigationParameters parameters = new NavigationParameters { { "Phone", phone } };
		bool animated = !_device.IsIosPlatform;
		CheckResult(await INavigationServiceExtensions.NavigateAsync(nav, "TicketListPage", parameters, null, animated));
	}

	public static async Task ShowActivePasses(this INavigationService nav, bool fromMenu)
	{
		string name = (fromMenu ? "AppNavigationPage/MainPage/ActivePassListPage" : NavigationKnown.MainRoot("MainPage/ActivePassListPage"));
		bool animated = !_device.IsIosPlatform;
		CheckResult(await INavigationServiceExtensions.NavigateAsync(nav, name, null, null, animated));
	}

	public static async Task ShowPassesForBuying(this INavigationService nav, bool fromMenu)
	{
		string name = (fromMenu ? "AppNavigationPage/MainPage/PassesForBuyingPage" : NavigationKnown.MainRoot("MainPage/PassesForBuyingPage"));
		bool animated = !_device.IsIosPlatform;
		CheckResult(await INavigationServiceExtensions.NavigateAsync(nav, name, null, null, animated));
	}

	public static async Task ShowCardReplenishment(this INavigationService nav, bool fromMenu)
	{
		string name = (fromMenu ? "AppNavigationPage/MainPage/CardReplenishmentPage" : NavigationKnown.MainRoot("MainPage/CardReplenishmentPage"));
		bool animated = !_device.IsIosPlatform;
		CheckResult(await INavigationServiceExtensions.NavigateAsync(nav, name, null, null, animated));
	}

	public static async Task ShowReplenishments(this INavigationService nav, bool fromMenu)
	{
		string name = (fromMenu ? "AppNavigationPage/MainPage/ReplenishmentListPage" : "ReplenishmentListPage");
		bool animated = !_device.IsIosPlatform;
		CheckResult(await INavigationServiceExtensions.NavigateAsync(nav, name, null, null, animated));
	}

	public static async Task ShowMain(this INavigationService nav, bool showChooseRegion)
	{
		NavigationParameters parameters = new NavigationParameters { { "ShowChooseRegion", showChooseRegion } };
		CheckResult(await nav.NavigateAsync(NavigationKnown.MainRoot("MainPage"), parameters));
	}

	public static async Task ShowSupport(this INavigationService nav)
	{
		bool animated = !_device.IsIosPlatform;
		CheckResult(await INavigationServiceExtensions.NavigateAsync(nav, "AppNavigationPage/MainPage/SupportPage", null, null, animated));
	}

	public static async Task ShowAccountClosing(this INavigationService nav)
	{
		bool animated = !_device.IsIosPlatform;
		CheckResult(await INavigationServiceExtensions.NavigateAsync(nav, "AppNavigationPage/MainPage/AccountClosingPage", null, null, animated));
	}

	public static async Task ShowAboutProblem(this INavigationService nav)
	{
		bool animated = !_device.IsIosPlatform;
		CheckResult(await INavigationServiceExtensions.NavigateAsync(nav, "AboutProblemPage", null, null, animated));
	}

	public static async Task ShowPhoneVerification(this INavigationService nav)
	{
		CheckResult(await nav.NavigateAsync(NavigationKnown.NavigationRoot("TelegramPhoneVerificationPage")));
	}

	public static async Task ShowOldPhoneVerification(this INavigationService nav, string phoneNumber, bool isLicenseRead)
	{
		NavigationParameters parameters = new NavigationParameters
		{
			{ "PhoneNumber", phoneNumber },
			{ "IsLicenseRead", isLicenseRead }
		};
		CheckResult(await nav.NavigateAsync("PhoneVerificationPage", parameters));
	}

	public static async Task ShowSettings(this INavigationService nav)
	{
		bool animated = !_device.IsIosPlatform;
		CheckResult(await INavigationServiceExtensions.NavigateAsync(nav, "AppNavigationPage/MainPage/SettingsPage", null, null, animated));
	}

	public static async Task<string> ShowQrScanning(this INavigationService nav, QrCodeScanningVmParams ps)
	{
		TaskCompletionSource<string> awaitedQrCode = new TaskCompletionSource<string>();
		NavigationParameters navigationParameters = new NavigationParameters
		{
			{ "AwaitedQrCode", awaitedQrCode },
			{ "Params", ps }
		};
		CheckResult(await nav.NavigateAsync("QrCodeScanningPage", navigationParameters, animated: !_device.IsIosPlatform, useModalNavigation: true));
		return await awaitedQrCode.Task;
	}

	public static async Task ShowActivePassSelection(this INavigationService nav)
	{
		bool animated = !_device.IsIosPlatform;
		CheckResult(await INavigationServiceExtensions.NavigateAsync(nav, "ActivePassSelectionPage", null, null, animated));
	}

	public static async Task ShowPayTypeSelection(this INavigationService nav, bool canBuyTicket)
	{
		NavigationParameters parameters = new NavigationParameters { { "CanBuyTicket", canBuyTicket } };
		bool animated = !_device.IsIosPlatform;
		CheckResult(await INavigationServiceExtensions.NavigateAsync(nav, "PayTypeSelectionPage", parameters, null, animated));
	}

	public static async Task ShowSubRouteSelectionPage(this INavigationService nav, SubRouteManualSelectionType selectionType, ActivePass selectedPass)
	{
		NavigationParameters parameters = new NavigationParameters
		{
			{ "SelectionType", selectionType },
			{ "SelectedPass", selectedPass }
		};
		bool animated = !_device.IsIosPlatform;
		CheckResult(await INavigationServiceExtensions.NavigateAsync(nav, "SubRouteManualSelectionPage", parameters, null, animated));
	}

	public static async Task ShowInStopSelection(this INavigationService nav)
	{
		bool animated = !_device.IsIosPlatform;
		CheckResult(await INavigationServiceExtensions.NavigateAsync(nav, "InStopSelectionPage", null, null, animated));
	}

	public static async Task ShowOutStopSelection(this INavigationService nav, RouteStop inStop)
	{
		NavigationParameters parameters = new NavigationParameters { { "InStop", inStop } };
		bool animated = !_device.IsIosPlatform;
		CheckResult(await INavigationServiceExtensions.NavigateAsync(nav, "OutStopSelectionPage", parameters, null, animated));
	}

	public static async Task ShowMainWithSelectedStops(this INavigationService nav, RouteZone selectionResult)
	{
		NavigationParameters parameters = new NavigationParameters { { "OutStopSelectionPageParams.Result", selectionResult } };
		string name = NavigationKnown.MainRoot("MainPage");
		bool animated = !_device.IsIosPlatform;
		CheckResult(await INavigationServiceExtensions.NavigateAsync(nav, name, parameters, null, animated));
	}

	private static void CheckResult(INavigationResult result)
	{
		if (result != null && !result.Success)
		{
			ExceptionDispatchInfo.Capture(result.Exception).Throw();
		}
	}
}
