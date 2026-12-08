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

[XamlFilePath("Views\\ErrorPage.xaml")]
public class ErrorPage : ContentPage
{
	public ErrorPage()
	{
		InitializeComponent();
	}

	[GeneratedCode("Xamarin.Forms.Build.Tasks.XamlG", "2.0.0.0")]
	private void InitializeComponent()
	{
		if (ResourceLoader.IsEnabled && ResourceLoader.CanProvideContentFor(new ResourceLoader.ResourceLoadingQuery
		{
			AssemblyName = typeof(ErrorPage).GetTypeInfo().Assembly.GetName(),
			ResourcePath = "Views/ErrorPage.xaml",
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
		Label label;
		VisualDiagnostics.RegisterSourceInfo(label = new Label(), new Uri("Views\\ErrorPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 12, 10);
		BindingExtension bindingExtension;
		VisualDiagnostics.RegisterSourceInfo(bindingExtension = new BindingExtension(), new Uri("Views\\ErrorPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 13, 30);
		Button button;
		VisualDiagnostics.RegisterSourceInfo(button = new Button(), new Uri("Views\\ErrorPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 13, 10);
		StackLayout stackLayout;
		VisualDiagnostics.RegisterSourceInfo(stackLayout = new StackLayout(), new Uri("Views\\ErrorPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 11, 8);
		BindingExtension bindingExtension2;
		VisualDiagnostics.RegisterSourceInfo(bindingExtension2 = new BindingExtension(), new Uri("Views\\ErrorPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 15, 14);
		Label label2;
		VisualDiagnostics.RegisterSourceInfo(label2 = new Label(), new Uri("Views\\ErrorPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 15, 8);
		StackLayout stackLayout2;
		VisualDiagnostics.RegisterSourceInfo(stackLayout2 = new StackLayout(), new Uri("Views\\ErrorPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 10, 6);
		ScrollView scrollView;
		VisualDiagnostics.RegisterSourceInfo(scrollView = new ScrollView(), new Uri("Views\\ErrorPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 8, 4);
		ErrorPage errorPage;
		VisualDiagnostics.RegisterSourceInfo(errorPage = this, new Uri("Views\\ErrorPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 2, 2);
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(errorPage) ?? new NameScope());
		NameScope.SetNameScope(errorPage, nameScope);
		errorPage.SetValue(NavigationPage.HasNavigationBarProperty, false);
		stackLayout2.SetValue(View.VerticalOptionsProperty, LayoutOptions.FillAndExpand);
		stackLayout2.SetValue(View.HorizontalOptionsProperty, LayoutOptions.FillAndExpand);
		stackLayout.SetValue(StackLayout.OrientationProperty, StackOrientation.Horizontal);
		label.SetValue(Label.TextProperty, "Ошибка");
		label.SetValue(Label.TextColorProperty, Color.Red);
		BindableProperty fontSizeProperty = Label.FontSizeProperty;
		FontSizeConverter fontSizeConverter = new FontSizeConverter();
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 5];
		array[0] = label;
		array[1] = stackLayout;
		array[2] = stackLayout2;
		array[3] = scrollView;
		array[4] = errorPage;
		object service;
		xamlServiceProvider.Add(typeFromHandle, service = new SimpleValueTargetProvider(array, Label.FontSizeProperty, nameScope));
		xamlServiceProvider.Add(typeof(IReferenceProvider), service);
		Type typeFromHandle2 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver = new XmlNamespaceResolver();
		xmlNamespaceResolver.Add("", "http://xamarin.com/schemas/2014/forms");
		xmlNamespaceResolver.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver.Add("vm", "clr-namespace:TransportMobileClient.ViewModels;assembly=TransportMobileClient");
		xamlServiceProvider.Add(typeFromHandle2, new XamlTypeResolver(xmlNamespaceResolver, typeof(ErrorPage).GetTypeInfo().Assembly));
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(12, 46)));
		label.SetValue(fontSizeProperty, ((IExtendedTypeConverter)fontSizeConverter).ConvertFromInvariantString("Large", (IServiceProvider)xamlServiceProvider));
		label.SetValue(View.HorizontalOptionsProperty, LayoutOptions.StartAndExpand);
		label.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
		stackLayout.Children.Add(label);
		button.SetValue(Button.TextProperty, "Выход");
		bindingExtension.Path = "QuitCmd";
		BindingBase binding = ((IMarkupExtension<BindingBase>)bindingExtension).ProvideValue((IServiceProvider)null);
		button.SetBinding(Button.CommandProperty, binding);
		stackLayout.Children.Add(button);
		stackLayout2.Children.Add(stackLayout);
		bindingExtension2.Path = "ErrorText";
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)bindingExtension2).ProvideValue((IServiceProvider)null);
		label2.SetBinding(Label.TextProperty, binding2);
		label2.SetValue(View.HorizontalOptionsProperty, LayoutOptions.FillAndExpand);
		label2.SetValue(View.VerticalOptionsProperty, LayoutOptions.FillAndExpand);
		stackLayout2.Children.Add(label2);
		scrollView.Content = stackLayout2;
		errorPage.SetValue(ContentPage.ContentProperty, scrollView);
	}

	private void __InitComponentRuntime()
	{
		this.LoadFromXaml(typeof(ErrorPage));
	}
}
