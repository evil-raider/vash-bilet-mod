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

[XamlFilePath("Views\\IndicatorPopup.xaml")]
public class IndicatorPopup : ContentPage
{
	public IndicatorPopup()
	{
		InitializeComponent();
	}

	[GeneratedCode("Xamarin.Forms.Build.Tasks.XamlG", "2.0.0.0")]
	private void InitializeComponent()
	{
		if (ResourceLoader.IsEnabled && ResourceLoader.CanProvideContentFor(new ResourceLoader.ResourceLoadingQuery
		{
			AssemblyName = typeof(IndicatorPopup).GetTypeInfo().Assembly.GetName(),
			ResourcePath = "Views/IndicatorPopup.xaml",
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
		VisualDiagnostics.RegisterSourceInfo(staticResourceExtension = new StaticResourceExtension(), new Uri("Views\\IndicatorPopup.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 10, 24);
		ActivityIndicator activityIndicator;
		VisualDiagnostics.RegisterSourceInfo(activityIndicator = new ActivityIndicator(), new Uri("Views\\IndicatorPopup.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 10, 6);
		BindingExtension bindingExtension;
		VisualDiagnostics.RegisterSourceInfo(bindingExtension = new BindingExtension(), new Uri("Views\\IndicatorPopup.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 12, 12);
		StaticResourceExtension staticResourceExtension2;
		VisualDiagnostics.RegisterSourceInfo(staticResourceExtension2 = new StaticResourceExtension(), new Uri("Views\\IndicatorPopup.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 12, 34);
		Label label;
		VisualDiagnostics.RegisterSourceInfo(label = new Label(), new Uri("Views\\IndicatorPopup.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 12, 6);
		StackLayout stackLayout;
		VisualDiagnostics.RegisterSourceInfo(stackLayout = new StackLayout(), new Uri("Views\\IndicatorPopup.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 9, 4);
		IndicatorPopup indicatorPopup;
		VisualDiagnostics.RegisterSourceInfo(indicatorPopup = this, new Uri("Views\\IndicatorPopup.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 2, 2);
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(indicatorPopup) ?? new NameScope());
		NameScope.SetNameScope(indicatorPopup, nameScope);
		indicatorPopup.IsInNativeLayout = false;
		indicatorPopup.SetValue(VisualElement.OpacityProperty, 0.7);
		indicatorPopup.SetValue(VisualElement.BackgroundColorProperty, Color.Black);
		indicatorPopup.SetValue(NavigationPage.HasNavigationBarProperty, false);
		stackLayout.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
		stackLayout.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
		staticResourceExtension.Key = "White";
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 3];
		array[0] = activityIndicator;
		array[1] = stackLayout;
		array[2] = indicatorPopup;
		object service;
		xamlServiceProvider.Add(typeFromHandle, service = new SimpleValueTargetProvider(array, ActivityIndicator.ColorProperty, nameScope));
		xamlServiceProvider.Add(typeof(IReferenceProvider), service);
		Type typeFromHandle2 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver = new XmlNamespaceResolver();
		xmlNamespaceResolver.Add("", "http://xamarin.com/schemas/2014/forms");
		xmlNamespaceResolver.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver.Add("vm", "clr-namespace:TransportMobileClient.ViewModels;assembly=TransportMobileClient");
		xamlServiceProvider.Add(typeFromHandle2, new XamlTypeResolver(xmlNamespaceResolver, typeof(IndicatorPopup).GetTypeInfo().Assembly));
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(10, 24)));
		object obj = ((IMarkupExtension)staticResourceExtension).ProvideValue((IServiceProvider)xamlServiceProvider);
		activityIndicator.Color = (Color)obj;
		activityIndicator.SetValue(ActivityIndicator.IsRunningProperty, true);
		activityIndicator.SetValue(VisualElement.HeightRequestProperty, 70.0);
		activityIndicator.SetValue(VisualElement.WidthRequestProperty, 70.0);
		stackLayout.Children.Add(activityIndicator);
		bindingExtension.Path = "Text";
		BindingBase binding = ((IMarkupExtension<BindingBase>)bindingExtension).ProvideValue((IServiceProvider)null);
		label.SetBinding(Label.TextProperty, binding);
		staticResourceExtension2.Key = "White";
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 3];
		array2[0] = label;
		array2[1] = stackLayout;
		array2[2] = indicatorPopup;
		object service2;
		xamlServiceProvider2.Add(typeFromHandle3, service2 = new SimpleValueTargetProvider(array2, Label.TextColorProperty, nameScope));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), service2);
		Type typeFromHandle4 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver2 = new XmlNamespaceResolver();
		xmlNamespaceResolver2.Add("", "http://xamarin.com/schemas/2014/forms");
		xmlNamespaceResolver2.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver2.Add("vm", "clr-namespace:TransportMobileClient.ViewModels;assembly=TransportMobileClient");
		xamlServiceProvider2.Add(typeFromHandle4, new XamlTypeResolver(xmlNamespaceResolver2, typeof(IndicatorPopup).GetTypeInfo().Assembly));
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(12, 34)));
		object obj2 = ((IMarkupExtension)staticResourceExtension2).ProvideValue((IServiceProvider)xamlServiceProvider2);
		label.TextColor = (Color)obj2;
		label.SetValue(Label.HorizontalTextAlignmentProperty, new TextAlignmentConverter().ConvertFromInvariantString("Center"));
		stackLayout.Children.Add(label);
		indicatorPopup.SetValue(ContentPage.ContentProperty, stackLayout);
	}

	private void __InitComponentRuntime()
	{
		this.LoadFromXaml(typeof(IndicatorPopup));
	}
}
