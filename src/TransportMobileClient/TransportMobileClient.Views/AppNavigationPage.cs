using System;
using System.CodeDom.Compiler;
using System.Reflection;
using Prism.Mvvm;
using Xamarin.Forms;
using Xamarin.Forms.Internals;
using Xamarin.Forms.Xaml;
using Xamarin.Forms.Xaml.Diagnostics;
using Xamarin.Forms.Xaml.Internals;

namespace TransportMobileClient.Views;

[XamlCompilation(XamlCompilationOptions.Compile)]
[XamlFilePath("Views\\AppNavigationPage.xaml")]
public class AppNavigationPage : NavigationPage
{
	public AppNavigationPage()
	{
		InitializeComponent();
	}

	[GeneratedCode("Xamarin.Forms.Build.Tasks.XamlG", "2.0.0.0")]
	private void InitializeComponent()
	{
		if (ResourceLoader.IsEnabled && ResourceLoader.CanProvideContentFor(new ResourceLoader.ResourceLoadingQuery
		{
			AssemblyName = typeof(AppNavigationPage).GetTypeInfo().Assembly.GetName(),
			ResourcePath = "Views/AppNavigationPage.xaml",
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
		StaticResourceExtension staticResourceExtension;
		VisualDiagnostics.RegisterSourceInfo(staticResourceExtension = new StaticResourceExtension(), new Uri("Views\\AppNavigationPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 8, 17);
		StaticResourceExtension staticResourceExtension2;
		VisualDiagnostics.RegisterSourceInfo(staticResourceExtension2 = new StaticResourceExtension(), new Uri("Views\\AppNavigationPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 10, 17);
		AppNavigationPage appNavigationPage;
		VisualDiagnostics.RegisterSourceInfo(appNavigationPage = this, new Uri("Views\\AppNavigationPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 2, 2);
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(appNavigationPage) ?? new NameScope());
		NameScope.SetNameScope(appNavigationPage, nameScope);
		appNavigationPage.SetValue(ViewModelLocator.AutowireViewModelProperty, new bool?(true));
		appNavigationPage.SetValue(NavigationPage.HasNavigationBarProperty, true);
		staticResourceExtension.Key = "BarBackground";
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 1];
		array[0] = appNavigationPage;
		object service;
		xamlServiceProvider.Add(typeFromHandle, service = new SimpleValueTargetProvider(array, NavigationPage.BarBackgroundColorProperty, nameScope));
		xamlServiceProvider.Add(typeof(IReferenceProvider), service);
		Type typeFromHandle2 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver = new XmlNamespaceResolver();
		xmlNamespaceResolver.Add("", "http://xamarin.com/schemas/2014/forms");
		xmlNamespaceResolver.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver.Add("prism", "clr-namespace:Prism.Mvvm;assembly=Prism.Forms");
		xamlServiceProvider.Add(typeFromHandle2, new XamlTypeResolver(xmlNamespaceResolver, typeof(AppNavigationPage).GetTypeInfo().Assembly));
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(8, 17)));
		object obj = ((IMarkupExtension)staticResourceExtension).ProvideValue((IServiceProvider)xamlServiceProvider);
		appNavigationPage.BarBackgroundColor = (Color)obj;
		appNavigationPage.SetValue(VisualElement.BackgroundColorProperty, new Color(0.1882352977991104, 0.1882352977991104, 0.1882352977991104, 1.0));
		staticResourceExtension2.Key = "Accent";
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 1];
		array2[0] = appNavigationPage;
		object service2;
		xamlServiceProvider2.Add(typeFromHandle3, service2 = new SimpleValueTargetProvider(array2, NavigationPage.BarTextColorProperty, nameScope));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), service2);
		Type typeFromHandle4 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver2 = new XmlNamespaceResolver();
		xmlNamespaceResolver2.Add("", "http://xamarin.com/schemas/2014/forms");
		xmlNamespaceResolver2.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver2.Add("prism", "clr-namespace:Prism.Mvvm;assembly=Prism.Forms");
		xamlServiceProvider2.Add(typeFromHandle4, new XamlTypeResolver(xmlNamespaceResolver2, typeof(AppNavigationPage).GetTypeInfo().Assembly));
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(10, 17)));
		object obj2 = ((IMarkupExtension)staticResourceExtension2).ProvideValue((IServiceProvider)xamlServiceProvider2);
		appNavigationPage.BarTextColor = (Color)obj2;
	}

	private void __InitComponentRuntime()
	{
		this.LoadFromXaml(typeof(AppNavigationPage));
	}
}
