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

[XamlCompilation(XamlCompilationOptions.Compile)]
[XamlFilePath("Views\\CheckPage.xaml")]
public class CheckPage : BaseContentPage
{
	public CheckPage()
	{
		InitializeComponent();
	}

	[GeneratedCode("Xamarin.Forms.Build.Tasks.XamlG", "2.0.0.0")]
	private void InitializeComponent()
	{
		if (ResourceLoader.IsEnabled && ResourceLoader.CanProvideContentFor(new ResourceLoader.ResourceLoadingQuery
		{
			AssemblyName = typeof(CheckPage).GetTypeInfo().Assembly.GetName(),
			ResourcePath = "Views/CheckPage.xaml",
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
		VisualDiagnostics.RegisterSourceInfo(bindingExtension = new BindingExtension(), new Uri("Views\\CheckPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 14, 18);
		WebView webView;
		VisualDiagnostics.RegisterSourceInfo(webView = new WebView(), new Uri("Views\\CheckPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 14, 10);
		Grid grid;
		VisualDiagnostics.RegisterSourceInfo(grid = new Grid(), new Uri("Views\\CheckPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 13, 8);
		PageTemplate pageTemplate;
		VisualDiagnostics.RegisterSourceInfo(pageTemplate = new PageTemplate(), new Uri("Views\\CheckPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 11, 4);
		CheckPage checkPage;
		VisualDiagnostics.RegisterSourceInfo(checkPage = this, new Uri("Views\\CheckPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 2, 2);
		NameScope value = (NameScope)(NameScope.GetNameScope(checkPage) ?? new NameScope());
		NameScope.SetNameScope(checkPage, value);
		bindingExtension.Path = "Url";
		BindingBase binding = ((IMarkupExtension<BindingBase>)bindingExtension).ProvideValue((IServiceProvider)null);
		webView.SetBinding(WebView.SourceProperty, binding);
		grid.Children.Add(webView);
		pageTemplate.Body = grid;
		checkPage.SetValue(ContentPage.ContentProperty, pageTemplate);
	}

	private void __InitComponentRuntime()
	{
		this.LoadFromXaml(typeof(CheckPage));
	}
}
