using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Threading.Tasks;
using System.Xml;
using NLog;
using NLog.Config;
using Prism;
using Prism.DryIoc;
using Prism.Ioc;
using TransportMobileClient.Services;
using TransportMobileClient.Services.Workers;
using TransportMobileClient.Storage;
using TransportMobileClient.Utils;
using TransportMobileClient.ViewModels;
using Xamarin.Essentials;
using Xamarin.Forms;
using Xamarin.Forms.Internals;
using Xamarin.Forms.PlatformConfiguration.AndroidSpecific;
using Xamarin.Forms.Xaml;
using Xamarin.Forms.Xaml.Diagnostics;
using Xamarin.Forms.Xaml.Internals;

namespace TransportMobileClient;

[XamlFilePath("App.xaml")]
public class App : PrismApplication, IApp
{
	private static ILogger Log = LogManager.CreateNullLogger();

	private HttpAdministrationService _httpAdminService;

	public static string LogsDir { get; private set; }

	public string VersionName => AppInfo.VersionString;

	public string VersionCode => AppInfo.BuildString;

	public Version Version { get; } = Version.Parse(AppInfo.VersionString);

	public App(IPlatformInitializer initializer)
		: base(initializer)
	{
		AppDomain.CurrentDomain.UnhandledException += (object _, UnhandledExceptionEventArgs args) =>
		{
			ProcessUnhandledException(args.ExceptionObject as Exception);
		};
		TaskScheduler.UnobservedTaskException += (object _, UnobservedTaskExceptionEventArgs args) =>
		{
			ProcessUnhandledException(args.Exception);
		};
		PageAppearing += (object _, Page page) =>
		{
			Log.Debug("Page -> " + page.GetType().Name);
			Diag.Write("App", $"PageAppearing -> {Diag.ObjTag(page)} nav={Diag.NavStack()}");
		};
	}

	public void Kill()
	{
		Process.GetCurrentProcess().Kill();
	}

	protected override void RegisterTypes(IContainerRegistry ioc)
	{
		if (ioc.IsRegistered<IApp>())
		{
			Log.Warn("RegisterTypes called second time");
			return;
		}
		SqliteStorage instance = InitDatabase();
		ioc.RegisterInstance(instance);
		ioc.RegisterInstance((IApp)this);
		ioc.RegisterTypes();
	}

	protected override void OnInitialized()
	{
	}

	protected override void OnStart()
	{
		Diag.Write("App", "OnStart");
		if (DesignMode.IsDesignModeEnabled)
		{
			return;
		}
		Exception initException = null;
		try
		{
			using (ExecTimer.Start((ExecTimer t) =>
			{
				Console.WriteLine($"InitializeComponent() elapsed={t.ElapsedMs}ms");
			}))
			{
				InitializeComponent();
			}
		}
		catch (Exception ex)
		{
			if (Log.IsErrorEnabled)
			{
				Log.Error(ex);
			}
			else
			{
				Console.Error.WriteLine(ex);
			}
			initException = ex;
		}
		NavigateToFirstPage(initException);
	}

	protected override void OnResume()
	{
		Log.Trace("OnResume()");
		Diag.Write("App", "OnResume nav=" + Diag.NavStack());
		base.OnResume();
		Container.Resolve<IBackgroundTaskManagerActor>().Resume();
		try
		{
			Container.Resolve<TransportMobileClient.Events.IEvents>().Publish<TransportMobileClient.Events.AppResumedEvent>();
		}
		catch (Exception exception)
		{
			Log.Error(exception, "OnResume event publish failed");
		}
	}

	protected override void OnSleep()
	{
		Log.Trace("OnSleep()");
		Diag.Write("App", "OnSleep nav=" + Diag.NavStack());
		base.OnSleep();
		_httpAdminService?.StopSafe();
		Container.Resolve<IBackgroundTaskManagerActor>().Pause();
		try
		{
			Container.Resolve<TransportMobileClient.Events.IEvents>().Publish<TransportMobileClient.Events.AppSleptEvent>();
		}
		catch (Exception exception)
		{
			Log.Error(exception, "OnSleep event publish failed");
		}
	}

	public static void InitLogging(string logsDir)
	{
		if (LogsDir.IsNotNullNorEmpty())
		{
			return;
		}
		LogsDir = logsDir;
		using (ExecTimer.Start((ExecTimer t) =>
		{
			Log.Debug($"InitLogging() elapsed={t.ElapsedMs}ms");
		}))
		{
			LogManager.Configuration = new XmlLoggingConfiguration(XmlReader.Create(new StringReader(GetEmbeddedResourceStream(typeof(App), "NLog.config").Replace("%logs_dir%", logsDir))), null);
			Log = Logs.Get<App>();
			Log.Info("--- APP VERSION " + AppInfo.VersionString + " (" + AppInfo.BuildString + ") ---");
		}
	}

	private static SqliteStorage InitDatabase()
	{
		using (ExecTimer.Start((ExecTimer t) =>
		{
			Console.WriteLine($"InitDatabase() elapsed={t.ElapsedMs}ms");
		}))
		{
			try
			{
				string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "data.db");
				ClearUserDataForNewDb(text);
				bool trace = false;
				return SqliteStorage.OpenAt(text, trace).Result;
			}
			catch (Exception exception)
			{
				Log.Fatal(exception, "DB initialization failed");
				throw;
			}
		}
	}

	private static void ClearUserDataForNewDb(string dbPath)
	{
		if (!File.Exists(dbPath))
		{
			Log.Debug("Clearing user data store for new DB");
			UserDataStorage.ClearAll();
		}
	}

	[Conditional("DEBUG")]
	private void InitHttpAdminService()
	{
		try
		{
			_httpAdminService = Container.Resolve<HttpAdministrationService>();
			string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
			_httpAdminService.Start(folderPath, LogsDir);
		}
		catch (Exception exception)
		{
			Log.Error(exception, "Can't start HttpAdministrationService");
		}
	}

	private async void NavigateToFirstPage(Exception initException)
	{
		using (ExecTimer.Start((ExecTimer t) =>
		{
			Log.Debug($"NavigateToFirstPage() elapsed={t.ElapsedMs}ms");
		}))
		{
			FirstPageNavigator firstPageNavigator = Container.Resolve<FirstPageNavigator>();
			if (initException != null)
			{
				await firstPageNavigator.WhenException(initException);
				return;
			}
			IUserDataStorage userStorage = Container.Resolve<IUserDataStorage>();
			await firstPageNavigator.WhenNormal(userStorage);
		}
	}

	private static string GetEmbeddedResourceStream(Type assembly, string resourceFileName)
	{
		using (ExecTimer.Start((ExecTimer t) =>
		{
			Console.WriteLine($"GetEmbeddedResourceStream() elapsed={t.ElapsedMs}ms");
		}))
		{
			return assembly.GetResourceUtf8(resourceFileName);
		}
	}

	private static void ProcessUnhandledException(Exception ex)
	{
		if (ex != null)
		{
			if (Log.IsErrorEnabled)
			{
				Log.Error(ex);
			}
			else
			{
				Console.Error.WriteLine(ex);
			}
		}
	}

	public bool IsDialogShown()
	{
		return Container.Resolve<IAppDialogService>().IsDialogShown;
	}

	[GeneratedCode("Xamarin.Forms.Build.Tasks.XamlG", "2.0.0.0")]
	private void InitializeComponent()
	{
		if (ResourceLoader.IsEnabled && ResourceLoader.CanProvideContentFor(new ResourceLoader.ResourceLoadingQuery
		{
			AssemblyName = typeof(App).GetTypeInfo().Assembly.GetName(),
			ResourcePath = "App.xaml",
			Instance = this
		}))
		{
			__InitComponentRuntime();
			return;
		}
		if (XamlLoader.XamlFileProvider != null && XamlLoader.XamlFileProvider(GetType()) != null)
		{
			__InitComponentRuntime();
			return;
		}
		ResourceDictionary resourceDictionary;
		VisualDiagnostics.RegisterSourceInfo(resourceDictionary = new ResourceDictionary(), new Uri("App.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 12, 10);
		ResourceDictionary resourceDictionary2;
		VisualDiagnostics.RegisterSourceInfo(resourceDictionary2 = new ResourceDictionary(), new Uri("App.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 13, 10);
		ResourceDictionary resourceDictionary3;
		VisualDiagnostics.RegisterSourceInfo(resourceDictionary3 = new ResourceDictionary(), new Uri("App.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 14, 10);
		ResourceDictionary resourceDictionary4;
		VisualDiagnostics.RegisterSourceInfo(resourceDictionary4 = new ResourceDictionary(), new Uri("App.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 15, 10);
		ResourceDictionary resourceDictionary5;
		VisualDiagnostics.RegisterSourceInfo(resourceDictionary5 = new ResourceDictionary(), new Uri("App.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 16, 10);
		ResourceDictionary resourceDictionary6;
		VisualDiagnostics.RegisterSourceInfo(resourceDictionary6 = new ResourceDictionary(), new Uri("App.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 9, 6);
		App app;
		VisualDiagnostics.RegisterSourceInfo(app = this, new Uri("App.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 2, 2);
		NameScope value = (NameScope)(NameScope.GetNameScope(app) ?? new NameScope());
		NameScope.SetNameScope(app, value);
		app.Resources = resourceDictionary6;
		Uri source;
		resourceDictionary.SetAndLoadSource(source = new Uri("XamlResources/Converters.xaml;assembly=TransportMobileClient", UriKind.RelativeOrAbsolute), "XamlResources/Converters.xaml", typeof(App).GetTypeInfo().Assembly, new XmlLineInfo(12, 29));
		resourceDictionary.Source = source;
		resourceDictionary6.MergedDictionaries.Add(resourceDictionary);
		Uri source2;
		resourceDictionary2.SetAndLoadSource(source2 = new Uri("XamlResources/Colors.xaml;assembly=TransportMobileClient", UriKind.RelativeOrAbsolute), "XamlResources/Colors.xaml", typeof(App).GetTypeInfo().Assembly, new XmlLineInfo(13, 29));
		resourceDictionary2.Source = source2;
		resourceDictionary6.MergedDictionaries.Add(resourceDictionary2);
		Uri source3;
		resourceDictionary3.SetAndLoadSource(source3 = new Uri("XamlResources/ColorsYourTicket.xaml;assembly=TransportMobileClient", UriKind.RelativeOrAbsolute), "XamlResources/ColorsYourTicket.xaml", typeof(App).GetTypeInfo().Assembly, new XmlLineInfo(14, 29));
		resourceDictionary3.Source = source3;
		resourceDictionary6.MergedDictionaries.Add(resourceDictionary3);
		Uri source4;
		resourceDictionary4.SetAndLoadSource(source4 = new Uri("XamlResources/Strings.xaml;assembly=TransportMobileClient", UriKind.RelativeOrAbsolute), "XamlResources/Strings.xaml", typeof(App).GetTypeInfo().Assembly, new XmlLineInfo(15, 29));
		resourceDictionary4.Source = source4;
		resourceDictionary6.MergedDictionaries.Add(resourceDictionary4);
		Uri source5;
		resourceDictionary5.SetAndLoadSource(source5 = new Uri("XamlResources/Styles.xaml;assembly=TransportMobileClient", UriKind.RelativeOrAbsolute), "XamlResources/Styles.xaml", typeof(App).GetTypeInfo().Assembly, new XmlLineInfo(16, 29));
		resourceDictionary5.Source = source5;
		resourceDictionary6.MergedDictionaries.Add(resourceDictionary5);
		app.SetValue(Xamarin.Forms.PlatformConfiguration.AndroidSpecific.Application.WindowSoftInputModeAdjustProperty, WindowSoftInputModeAdjust.Pan);
		app.Resources = resourceDictionary6;
	}

	private void __InitComponentRuntime()
	{
		this.LoadFromXaml(typeof(App));
	}
}
