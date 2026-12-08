using System;
using System.CodeDom.Compiler;
using System.Reflection;
using TransportMobileClient.ViewModels;
using Xamarin.Forms;
using Xamarin.Forms.Internals;
using Xamarin.Forms.Xaml;
using Xamarin.Forms.Xaml.Diagnostics;
using Xamarin.Forms.Xaml.Internals;

namespace TransportMobileClient.Views;

[XamlFilePath("Views\\LicensePage.xaml")]
public class LicensePage : BaseContentPage
{
	public LicensePage()
	{
		InitializeComponent();
	}

	[GeneratedCode("Xamarin.Forms.Build.Tasks.XamlG", "2.0.0.0")]
	private void InitializeComponent()
	{
		if (ResourceLoader.IsEnabled && ResourceLoader.CanProvideContentFor(new ResourceLoader.ResourceLoadingQuery
		{
			AssemblyName = typeof(LicensePage).GetTypeInfo().Assembly.GetName(),
			ResourcePath = "Views/LicensePage.xaml",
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
		BindingExtension bindingExtension;
		VisualDiagnostics.RegisterSourceInfo(bindingExtension = new BindingExtension(), new Uri("Views\\LicensePage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 12, 26);
		CustomWebView customWebView;
		VisualDiagnostics.RegisterSourceInfo(customWebView = new CustomWebView(), new Uri("Views\\LicensePage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 12, 10);
		Grid grid;
		VisualDiagnostics.RegisterSourceInfo(grid = new Grid(), new Uri("Views\\LicensePage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 11, 8);
		PageTemplate pageTemplate;
		VisualDiagnostics.RegisterSourceInfo(pageTemplate = new PageTemplate(), new Uri("Views\\LicensePage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 9, 4);
		LicensePage licensePage;
		VisualDiagnostics.RegisterSourceInfo(licensePage = this, new Uri("Views\\LicensePage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 2, 2);
		NameScope value = (NameScope)(NameScope.GetNameScope(licensePage) ?? new NameScope());
		NameScope.SetNameScope(licensePage, value);
		licensePage.SetValue(Page.TitleProperty, "Лицензионное соглашение");
		bindingExtension.Path = "Url";
		BindingBase binding = ((IMarkupExtension<BindingBase>)bindingExtension).ProvideValue((IServiceProvider)null);
		customWebView.SetBinding(WebView.SourceProperty, binding);
		customWebView.SetValue(View.HorizontalOptionsProperty, LayoutOptions.FillAndExpand);
		customWebView.SetValue(View.VerticalOptionsProperty, LayoutOptions.FillAndExpand);
		grid.Children.Add(customWebView);
		pageTemplate.Body = grid;
		licensePage.SetValue(ContentPage.ContentProperty, pageTemplate);
	}

	private void __InitComponentRuntime()
	{
		this.LoadFromXaml(typeof(LicensePage));
	}
}
