using System;
using DryIoc;
using Prism.DryIoc;
using Prism.Ioc;
using Server.Client;
using TransportMobileClient.Events;
using TransportMobileClient.Features.CardReplenishment;
using TransportMobileClient.Features.Registration;
using TransportMobileClient.Services;
using TransportMobileClient.Services.BankList;
using TransportMobileClient.Services.DeviceMetrics;
using TransportMobileClient.Services.Scanner;
using TransportMobileClient.Services.Support;
using TransportMobileClient.Services.Workers;
using TransportMobileClient.Services.Workers.ActivePasses;
using TransportMobileClient.Storage;
using TransportMobileClient.Utils;
using TransportMobileClient.ViewModels;
using TransportMobileClient.ViewModels.Main;
using TransportMobileClient.Views;

namespace TransportMobileClient;

internal static class DependencyConfig
{
	public static void RegisterTypes(this IContainerRegistry ioc)
	{
		using (ExecTimer.Start((ExecTimer t) =>
		{
			Console.WriteLine($"RegisterTypes() elapsed={t.ElapsedMs}ms");
		}))
		{
			ioc.RegisterForNavigation();
			ioc.RegisterDialogs();
			ioc.RegisterHttpClientFactory();
			ioc.RegisterWithDryIoc();
			ioc.RegisterOther();
		}
	}

	private static void RegisterDialogs(this IContainerRegistry ioc)
	{
		ioc.RegisterDialog<InfoDialog>();
		ioc.RegisterDialog<RegionSelectionDialog, RegionSelectionDialogVM>();
		ioc.RegisterDialog<PassBuyingConfirmationDialog, PassBuyingConfirmationDialogVM>();
		ioc.RegisterDialog<BankSelectionDialog, BankSelectionDialogVM>();
	}

	private static void RegisterHttpClientFactory(this IContainerRegistry ioc)
	{
		if (!ioc.IsRegistered<IHttpClientFactory>())
		{
			ioc.RegisterSingleton<IHttpClientFactory, DefaultHttpClientFactory>();
		}
	}

	private static void RegisterWithDryIoc(this IContainerRegistry ioc)
	{
		ioc.GetContainer().Register<IUserDataStorage, UserDataStorage>(Reuse.Singleton);
		ioc.GetContainer().RegisterMapping<ISignatureKeyProvider, IUserDataStorage>();
	}

	private static void RegisterOther(this IContainerRegistry ioc)
	{
		ioc.Register<IBackgroundServerWorker, BackgroundTaskManager>();
		ioc.RegisterSingleton<IBackgroundTaskManagerActor, BackgroundTaskManagerActor>();
		ioc.Register<IBarcodeScanner, BarcodeScanner>();
		ioc.RegisterSingleton<IDeviceTime, DeviceTime>();
		ioc.RegisterSingleton<IDevice, MyDevice>();
		ioc.RegisterSingleton<IRsaKeyGenerator, RsaKeyGenerator>();
		ioc.RegisterSingleton<IDeviceMetricsProvider, DeviceMetricsProvider>();
		ioc.RegisterSingleton<UserDataStorage>();
		ioc.RegisterSingleton<ISignService, SignService>();
		ioc.RegisterSingleton<SqliteRepository>();
		ioc.RegisterSingleton<ViewModelState>();
		ioc.RegisterSingleton<ITestFlagStorage, TestFlagStorage>();
		ioc.RegisterSingleton<ILauncher, MyLauncher>();
		ioc.RegisterSingleton<IEvents, TransportMobileClient.Events.Events>();
		ioc.Register<HttpAdministrationService>();
		ioc.Register<IServerClient, ServerClient>();
		ioc.Register<ILogsReader, LogsReader>();
		ioc.RegisterSingleton<IAppDialogService, AppDialogService>();
		ioc.Register<SaveSelectedRouteRegionIdIfNew>();
		ioc.Register<IMyTimerFactory, MyTimerFactory>();
		ioc.Register<ITasking, Tasking>();
		ioc.Register<IMainBuyPassInteractor, MainBuyPassInteractor>();
		ioc.Register<ISetAutoReplenishmentInteractor, SetAutoReplenishmentInteractor>();
		ioc.Register<IGroupTicketsByDateInteractor, GroupTicketsByDateInteractor>();
		ioc.Register<ILoadReplenishmentGroupsInteractor, LoadReplenishmentGroupsInteractor>();
		ioc.Register<IActivePassesWorkerCache, ActivePassesWorkerCache>();
		ioc.Register<ILoadActivePassesInteractor, LoadActivePassesInteractor>();
		ioc.Register<ILoadPassesForBuyingInteractor, LoadPassesForBuyingInteractor>();
		ioc.Register<IPassForBuyingSelector, PassForBuyingSelector>();
		ioc.Register<IGetPassForPaymentInteractor, GetPassForPaymentInteractor>();
		ioc.Register<IGetActivePassWithOverlappingDatesInteractor, GetActivePassWithOverlappingDatesInteractor>();
		ioc.Register<ISendSbpSubscriptionToServerInteractor, SendSbpSubscriptionToServerInteractor>();
		ioc.Register<IBankListLoader, BankListLoader>();
		ioc.Register<IRegistrationInteractor, RegistrationInteractor>();
		ioc.RegisterSingleton<AutoUseSettingsService>();
		ioc.RegisterSingleton<AutoBuySettingsService>();
		ioc.RegisterSingleton<AutoReplenishmentSettingsService>();
		ioc.Register<AutoUsePassInteractor>();
		ioc.RegisterSingleton<AutoReplenishmentInteractor>();
		ioc.RegisterSingleton<AutoBuyFlowCoordinator>();
		ioc.Register<CardIncrementInteractor>();
	}
}
