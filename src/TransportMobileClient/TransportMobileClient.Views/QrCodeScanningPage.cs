using System;
using System.CodeDom.Compiler;
using System.Reflection;
using System.Windows.Input;
using TransportMobileClient.ViewModels;
using Xamarin.Forms;
using Xamarin.Forms.Internals;
using Xamarin.Forms.Xaml;
using Xamarin.Forms.Xaml.Diagnostics;
using Xamarin.Forms.Xaml.Internals;

namespace TransportMobileClient.Views;

[XamlFilePath("Views\\QrCodeScanningPage.xaml")]
public class QrCodeScanningPage : BaseContentPage
{
	public QrCodeScanningPage()
	{
		InitializeComponent();
	}

	[GeneratedCode("Xamarin.Forms.Build.Tasks.XamlG", "2.0.0.0")]
	private void InitializeComponent()
	{
		if (ResourceLoader.IsEnabled && ResourceLoader.CanProvideContentFor(new ResourceLoader.ResourceLoadingQuery
		{
			AssemblyName = typeof(QrCodeScanningPage).GetTypeInfo().Assembly.GetName(),
			ResourcePath = "Views/QrCodeScanningPage.xaml",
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
		VisualDiagnostics.RegisterSourceInfo(bindingExtension = new BindingExtension(), new Uri("Views\\QrCodeScanningPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 9, 22);
		BindingExtension bindingExtension2;
		VisualDiagnostics.RegisterSourceInfo(bindingExtension2 = new BindingExtension(), new Uri("Views\\QrCodeScanningPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 10, 22);
		BindingExtension bindingExtension3;
		VisualDiagnostics.RegisterSourceInfo(bindingExtension3 = new BindingExtension(), new Uri("Views\\QrCodeScanningPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 11, 22);
		QrCodePreview qrCodePreview;
		VisualDiagnostics.RegisterSourceInfo(qrCodePreview = new QrCodePreview(), new Uri("Views\\QrCodeScanningPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 9, 6);
		Grid grid;
		VisualDiagnostics.RegisterSourceInfo(grid = new Grid(), new Uri("Views\\QrCodeScanningPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 8, 4);
		QrCodeScanningPage qrCodeScanningPage;
		VisualDiagnostics.RegisterSourceInfo(qrCodeScanningPage = this, new Uri("Views\\QrCodeScanningPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 2, 2);
		NameScope value = (NameScope)(NameScope.GetNameScope(qrCodeScanningPage) ?? new NameScope());
		NameScope.SetNameScope(qrCodeScanningPage, value);
		bindingExtension.Path = "QrCodeScannedCmd";
		BindingBase binding = ((IMarkupExtension<BindingBase>)bindingExtension).ProvideValue((IServiceProvider)null);
		qrCodePreview.SetBinding(QrCodePreview.QrCodeScannedCommandProperty, binding);
		bindingExtension2.Path = "TopText";
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)bindingExtension2).ProvideValue((IServiceProvider)null);
		qrCodePreview.SetBinding(QrCodePreview.TopTextProperty, binding2);
		bindingExtension3.Path = "BottomText";
		BindingBase binding3 = ((IMarkupExtension<BindingBase>)bindingExtension3).ProvideValue((IServiceProvider)null);
		qrCodePreview.SetBinding(QrCodePreview.BottomTextProperty, binding3);
		grid.Children.Add(qrCodePreview);
		qrCodeScanningPage.SetValue(ContentPage.ContentProperty, grid);
	}

	private void __InitComponentRuntime()
	{
		this.LoadFromXaml(typeof(QrCodeScanningPage));
	}
}
