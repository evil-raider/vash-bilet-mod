using System;
using System.CodeDom.Compiler;
using System.Reflection;
using System.Windows.Input;
using FFImageLoading.Forms;
using FFImageLoading.Svg.Forms;
using TransportMobileClient.ViewModels;
using Xamarin.Forms;
using Xamarin.Forms.Internals;
using Xamarin.Forms.Xaml;
using Xamarin.Forms.Xaml.Diagnostics;
using Xamarin.Forms.Xaml.Internals;

namespace TransportMobileClient.Views;

[XamlCompilation(XamlCompilationOptions.Compile)]
[XamlFilePath("Views\\SupportPage.xaml")]
public class SupportPage : BaseContentPage
{
	public SupportPage()
	{
		InitializeComponent();
	}

	[GeneratedCode("Xamarin.Forms.Build.Tasks.XamlG", "2.0.0.0")]
	private void InitializeComponent()
	{
		if (ResourceLoader.IsEnabled && ResourceLoader.CanProvideContentFor(new ResourceLoader.ResourceLoadingQuery
		{
			AssemblyName = typeof(SupportPage).GetTypeInfo().Assembly.GetName(),
			ResourcePath = "Views/SupportPage.xaml",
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
		RowDefinition rowDefinition;
		VisualDiagnostics.RegisterSourceInfo(rowDefinition = new RowDefinition(), new Uri("Views\\SupportPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 18, 14);
		RowDefinition rowDefinition2;
		VisualDiagnostics.RegisterSourceInfo(rowDefinition2 = new RowDefinition(), new Uri("Views\\SupportPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 20, 14);
		RowDefinition rowDefinition3;
		VisualDiagnostics.RegisterSourceInfo(rowDefinition3 = new RowDefinition(), new Uri("Views\\SupportPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 22, 14);
		RowDefinition rowDefinition4;
		VisualDiagnostics.RegisterSourceInfo(rowDefinition4 = new RowDefinition(), new Uri("Views\\SupportPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 24, 14);
		RowDefinition rowDefinition5;
		VisualDiagnostics.RegisterSourceInfo(rowDefinition5 = new RowDefinition(), new Uri("Views\\SupportPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 26, 14);
		RowDefinition rowDefinition6;
		VisualDiagnostics.RegisterSourceInfo(rowDefinition6 = new RowDefinition(), new Uri("Views\\SupportPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 28, 14);
		RowDefinition rowDefinition7;
		VisualDiagnostics.RegisterSourceInfo(rowDefinition7 = new RowDefinition(), new Uri("Views\\SupportPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 30, 14);
		Label label;
		VisualDiagnostics.RegisterSourceInfo(label = new Label(), new Uri("Views\\SupportPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 33, 12);
		BindingExtension bindingExtension;
		VisualDiagnostics.RegisterSourceInfo(bindingExtension = new BindingExtension(), new Uri("Views\\SupportPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 40, 37);
		TapGestureRecognizer tapGestureRecognizer;
		VisualDiagnostics.RegisterSourceInfo(tapGestureRecognizer = new TapGestureRecognizer(), new Uri("Views\\SupportPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 40, 16);
		SvgCachedImage svgCachedImage;
		VisualDiagnostics.RegisterSourceInfo(svgCachedImage = new SvgCachedImage(), new Uri("Views\\SupportPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 35, 12);
		Label label2;
		VisualDiagnostics.RegisterSourceInfo(label2 = new Label(), new Uri("Views\\SupportPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 44, 12);
		ColumnDefinition columnDefinition;
		VisualDiagnostics.RegisterSourceInfo(columnDefinition = new ColumnDefinition(), new Uri("Views\\SupportPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 50, 16);
		ColumnDefinition columnDefinition2;
		VisualDiagnostics.RegisterSourceInfo(columnDefinition2 = new ColumnDefinition(), new Uri("Views\\SupportPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 51, 16);
		SvgCachedImage svgCachedImage2;
		VisualDiagnostics.RegisterSourceInfo(svgCachedImage2 = new SvgCachedImage(), new Uri("Views\\SupportPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 53, 14);
		SvgCachedImage svgCachedImage3;
		VisualDiagnostics.RegisterSourceInfo(svgCachedImage3 = new SvgCachedImage(), new Uri("Views\\SupportPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 58, 14);
		Grid grid;
		VisualDiagnostics.RegisterSourceInfo(grid = new Grid(), new Uri("Views\\SupportPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 48, 12);
		StaticResourceExtension staticResourceExtension;
		VisualDiagnostics.RegisterSourceInfo(staticResourceExtension = new StaticResourceExtension(), new Uri("Views\\SupportPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 67, 26);
		BindingExtension bindingExtension2;
		VisualDiagnostics.RegisterSourceInfo(bindingExtension2 = new BindingExtension(), new Uri("Views\\SupportPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 71, 26);
		ImageButton imageButton;
		VisualDiagnostics.RegisterSourceInfo(imageButton = new ImageButton(), new Uri("Views\\SupportPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 66, 12);
		StaticResourceExtension staticResourceExtension2;
		VisualDiagnostics.RegisterSourceInfo(staticResourceExtension2 = new StaticResourceExtension(), new Uri("Views\\SupportPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 73, 26);
		BindingExtension bindingExtension3;
		VisualDiagnostics.RegisterSourceInfo(bindingExtension3 = new BindingExtension(), new Uri("Views\\SupportPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 77, 26);
		ImageButton imageButton2;
		VisualDiagnostics.RegisterSourceInfo(imageButton2 = new ImageButton(), new Uri("Views\\SupportPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 72, 12);
		Grid grid2;
		VisualDiagnostics.RegisterSourceInfo(grid2 = new Grid(), new Uri("Views\\SupportPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 15, 10);
		BindingExtension bindingExtension4;
		VisualDiagnostics.RegisterSourceInfo(bindingExtension4 = new BindingExtension(), new Uri("Views\\SupportPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 80, 17);
		Busy busy;
		VisualDiagnostics.RegisterSourceInfo(busy = new Busy(), new Uri("Views\\SupportPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 80, 10);
		Grid grid3;
		VisualDiagnostics.RegisterSourceInfo(grid3 = new Grid(), new Uri("Views\\SupportPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 14, 8);
		PageTemplate pageTemplate;
		VisualDiagnostics.RegisterSourceInfo(pageTemplate = new PageTemplate(), new Uri("Views\\SupportPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 12, 4);
		SupportPage supportPage;
		VisualDiagnostics.RegisterSourceInfo(supportPage = this, new Uri("Views\\SupportPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 2, 2);
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(supportPage) ?? new NameScope());
		NameScope.SetNameScope(supportPage, nameScope);
		grid2.SetValue(Grid.RowSpacingProperty, 0.0);
		rowDefinition.SetValue(RowDefinition.HeightProperty, new GridLengthTypeConverter().ConvertFromInvariantString("Auto"));
		((DefinitionCollection<RowDefinition>)grid2.GetValue(Grid.RowDefinitionsProperty)).Add(rowDefinition);
		rowDefinition2.SetValue(RowDefinition.HeightProperty, new GridLengthTypeConverter().ConvertFromInvariantString("Auto"));
		((DefinitionCollection<RowDefinition>)grid2.GetValue(Grid.RowDefinitionsProperty)).Add(rowDefinition2);
		rowDefinition3.SetValue(RowDefinition.HeightProperty, new GridLengthTypeConverter().ConvertFromInvariantString("Auto"));
		((DefinitionCollection<RowDefinition>)grid2.GetValue(Grid.RowDefinitionsProperty)).Add(rowDefinition3);
		rowDefinition4.SetValue(RowDefinition.HeightProperty, new GridLengthTypeConverter().ConvertFromInvariantString("Auto"));
		((DefinitionCollection<RowDefinition>)grid2.GetValue(Grid.RowDefinitionsProperty)).Add(rowDefinition4);
		rowDefinition5.SetValue(RowDefinition.HeightProperty, new GridLengthTypeConverter().ConvertFromInvariantString("*"));
		((DefinitionCollection<RowDefinition>)grid2.GetValue(Grid.RowDefinitionsProperty)).Add(rowDefinition5);
		rowDefinition6.SetValue(RowDefinition.HeightProperty, new GridLengthTypeConverter().ConvertFromInvariantString("Auto"));
		((DefinitionCollection<RowDefinition>)grid2.GetValue(Grid.RowDefinitionsProperty)).Add(rowDefinition6);
		rowDefinition7.SetValue(RowDefinition.HeightProperty, new GridLengthTypeConverter().ConvertFromInvariantString("Auto"));
		((DefinitionCollection<RowDefinition>)grid2.GetValue(Grid.RowDefinitionsProperty)).Add(rowDefinition7);
		label.SetValue(Grid.RowProperty, 0);
		label.SetValue(Label.TextProperty, "Есть вопросы?");
		label.SetValue(Label.FontFamilyProperty, "Bold");
		BindableProperty fontSizeProperty = Label.FontSizeProperty;
		FontSizeConverter fontSizeConverter = new FontSizeConverter();
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 5];
		array[0] = label;
		array[1] = grid2;
		array[2] = grid3;
		array[3] = pageTemplate;
		array[4] = supportPage;
		object service;
		xamlServiceProvider.Add(typeFromHandle, service = new SimpleValueTargetProvider(array, Label.FontSizeProperty, nameScope));
		xamlServiceProvider.Add(typeof(IReferenceProvider), service);
		Type typeFromHandle2 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver = new XmlNamespaceResolver();
		xmlNamespaceResolver.Add("", "http://xamarin.com/schemas/2014/forms");
		xmlNamespaceResolver.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver.Add("d", "http://xamarin.com/schemas/2014/forms/design");
		xmlNamespaceResolver.Add("mc", "http://schemas.openxmlformats.org/markup-compatibility/2006");
		xmlNamespaceResolver.Add("v", "clr-namespace:TransportMobileClient.Views;assembly=TransportMobileClient");
		xmlNamespaceResolver.Add("svg", "clr-namespace:FFImageLoading.Svg.Forms;assembly=FFImageLoading.Svg.Forms");
		xmlNamespaceResolver.Add("vm", "clr-namespace:TransportMobileClient.ViewModels;assembly=TransportMobileClient");
		xamlServiceProvider.Add(typeFromHandle2, new XamlTypeResolver(xmlNamespaceResolver, typeof(SupportPage).GetTypeInfo().Assembly));
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(33, 70)));
		label.SetValue(fontSizeProperty, ((IExtendedTypeConverter)fontSizeConverter).ConvertFromInvariantString("Large", (IServiceProvider)xamlServiceProvider));
		label.SetValue(View.MarginProperty, new Thickness(20.0, 20.0, 0.0, 0.0));
		grid2.Children.Add(label);
		svgCachedImage.SetValue(Grid.RowProperty, 1);
		svgCachedImage.SetValue(CachedImage.SourceProperty, new FFImageLoading.Forms.ImageSourceConverter().ConvertFromInvariantString("resource://TransportMobileClient.Resources.TelegramSupport.svg"));
		svgCachedImage.SetValue(VisualElement.HeightRequestProperty, 150.0);
		svgCachedImage.SetValue(VisualElement.WidthRequestProperty, 150.0);
		svgCachedImage.SetValue(View.MarginProperty, new Thickness(0.0, 20.0, 0.0, 0.0));
		bindingExtension.Path = "OpenTelegramChannelCmd";
		BindingBase binding = ((IMarkupExtension<BindingBase>)bindingExtension).ProvideValue((IServiceProvider)null);
		tapGestureRecognizer.SetBinding(TapGestureRecognizer.CommandProperty, binding);
		svgCachedImage.GestureRecognizers.Add(tapGestureRecognizer);
		grid2.Children.Add(svgCachedImage);
		label2.SetValue(Grid.RowProperty, 2);
		label2.SetValue(Label.TextProperty, "Telegram-канал");
		label2.SetValue(Label.FontFamilyProperty, "Regular");
		BindableProperty fontSizeProperty2 = Label.FontSizeProperty;
		FontSizeConverter fontSizeConverter2 = new FontSizeConverter();
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 5];
		array2[0] = label2;
		array2[1] = grid2;
		array2[2] = grid3;
		array2[3] = pageTemplate;
		array2[4] = supportPage;
		object service2;
		xamlServiceProvider2.Add(typeFromHandle3, service2 = new SimpleValueTargetProvider(array2, Label.FontSizeProperty, nameScope));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), service2);
		Type typeFromHandle4 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver2 = new XmlNamespaceResolver();
		xmlNamespaceResolver2.Add("", "http://xamarin.com/schemas/2014/forms");
		xmlNamespaceResolver2.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver2.Add("d", "http://xamarin.com/schemas/2014/forms/design");
		xmlNamespaceResolver2.Add("mc", "http://schemas.openxmlformats.org/markup-compatibility/2006");
		xmlNamespaceResolver2.Add("v", "clr-namespace:TransportMobileClient.Views;assembly=TransportMobileClient");
		xmlNamespaceResolver2.Add("svg", "clr-namespace:FFImageLoading.Svg.Forms;assembly=FFImageLoading.Svg.Forms");
		xmlNamespaceResolver2.Add("vm", "clr-namespace:TransportMobileClient.ViewModels;assembly=TransportMobileClient");
		xamlServiceProvider2.Add(typeFromHandle4, new XamlTypeResolver(xmlNamespaceResolver2, typeof(SupportPage).GetTypeInfo().Assembly));
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(44, 74)));
		label2.SetValue(fontSizeProperty2, ((IExtendedTypeConverter)fontSizeConverter2).ConvertFromInvariantString("Medium", (IServiceProvider)xamlServiceProvider2));
		label2.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
		label2.SetValue(View.MarginProperty, new Thickness(0.0, 20.0, 0.0, 0.0));
		grid2.Children.Add(label2);
		grid.SetValue(Grid.RowProperty, 3);
		grid.SetValue(Grid.RowSpacingProperty, 0.0);
		grid.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
		grid.SetValue(View.MarginProperty, new Thickness(0.0, 10.0, 0.0, 0.0));
		columnDefinition.SetValue(ColumnDefinition.WidthProperty, new GridLengthTypeConverter().ConvertFromInvariantString("Auto"));
		((DefinitionCollection<ColumnDefinition>)grid.GetValue(Grid.ColumnDefinitionsProperty)).Add(columnDefinition);
		columnDefinition2.SetValue(ColumnDefinition.WidthProperty, new GridLengthTypeConverter().ConvertFromInvariantString("Auto"));
		((DefinitionCollection<ColumnDefinition>)grid.GetValue(Grid.ColumnDefinitionsProperty)).Add(columnDefinition2);
		svgCachedImage2.SetValue(Grid.ColumnProperty, 0);
		svgCachedImage2.SetValue(VisualElement.HeightRequestProperty, 60.0);
		svgCachedImage2.SetValue(CachedImage.SourceProperty, new FFImageLoading.Forms.ImageSourceConverter().ConvertFromInvariantString("resource://TransportMobileClient.Resources.LogoIcon.svg"));
		svgCachedImage2.SetValue(View.MarginProperty, new Thickness(0.0));
		grid.Children.Add(svgCachedImage2);
		svgCachedImage3.SetValue(Grid.ColumnProperty, 1);
		svgCachedImage3.SetValue(VisualElement.WidthRequestProperty, 240.0);
		svgCachedImage3.SetValue(CachedImage.SourceProperty, new FFImageLoading.Forms.ImageSourceConverter().ConvertFromInvariantString("resource://TransportMobileClient.Resources.LogoText.svg"));
		svgCachedImage3.SetValue(View.VerticalOptionsProperty, LayoutOptions.End);
		svgCachedImage3.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Start);
		svgCachedImage3.SetValue(View.MarginProperty, new Thickness(5.0, 0.0, 0.0, 0.0));
		grid.Children.Add(svgCachedImage3);
		grid2.Children.Add(grid);
		imageButton.SetValue(Grid.RowProperty, 5);
		staticResourceExtension.Key = "RedButtonNew";
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		Type typeFromHandle5 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 5];
		array3[0] = imageButton;
		array3[1] = grid2;
		array3[2] = grid3;
		array3[3] = pageTemplate;
		array3[4] = supportPage;
		object service3;
		xamlServiceProvider3.Add(typeFromHandle5, service3 = new SimpleValueTargetProvider(array3, VisualElement.StyleProperty, nameScope));
		xamlServiceProvider3.Add(typeof(IReferenceProvider), service3);
		Type typeFromHandle6 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver3 = new XmlNamespaceResolver();
		xmlNamespaceResolver3.Add("", "http://xamarin.com/schemas/2014/forms");
		xmlNamespaceResolver3.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver3.Add("d", "http://xamarin.com/schemas/2014/forms/design");
		xmlNamespaceResolver3.Add("mc", "http://schemas.openxmlformats.org/markup-compatibility/2006");
		xmlNamespaceResolver3.Add("v", "clr-namespace:TransportMobileClient.Views;assembly=TransportMobileClient");
		xmlNamespaceResolver3.Add("svg", "clr-namespace:FFImageLoading.Svg.Forms;assembly=FFImageLoading.Svg.Forms");
		xmlNamespaceResolver3.Add("vm", "clr-namespace:TransportMobileClient.ViewModels;assembly=TransportMobileClient");
		xamlServiceProvider3.Add(typeFromHandle6, new XamlTypeResolver(xmlNamespaceResolver3, typeof(SupportPage).GetTypeInfo().Assembly));
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(67, 26)));
		object style = ((IMarkupExtension)staticResourceExtension).ProvideValue((IServiceProvider)xamlServiceProvider3);
		imageButton.Style = (Style)style;
		imageButton.SetValue(View.MarginProperty, new Thickness(20.0, 0.0, 20.0, 15.0));
		imageButton.SetValue(ImageButton.TextProperty, "Связь с разработчиком");
		imageButton.SetValue(ImageButton.ImageProperty, new Xamarin.Forms.ImageSourceConverter().ConvertFromInvariantString("resource://TransportMobileClient.Resources.ConnectToTelegram.svg"));
		bindingExtension2.Path = "OpenTelegramChannelCmd";
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)bindingExtension2).ProvideValue((IServiceProvider)null);
		imageButton.SetBinding(ImageButton.CommandProperty, binding2);
		grid2.Children.Add(imageButton);
		imageButton2.SetValue(Grid.RowProperty, 6);
		staticResourceExtension2.Key = "AccentButton";
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		Type typeFromHandle7 = typeof(IProvideValueTarget);
		object[] array4 = new object[0 + 5];
		array4[0] = imageButton2;
		array4[1] = grid2;
		array4[2] = grid3;
		array4[3] = pageTemplate;
		array4[4] = supportPage;
		object service4;
		xamlServiceProvider4.Add(typeFromHandle7, service4 = new SimpleValueTargetProvider(array4, VisualElement.StyleProperty, nameScope));
		xamlServiceProvider4.Add(typeof(IReferenceProvider), service4);
		Type typeFromHandle8 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver4 = new XmlNamespaceResolver();
		xmlNamespaceResolver4.Add("", "http://xamarin.com/schemas/2014/forms");
		xmlNamespaceResolver4.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver4.Add("d", "http://xamarin.com/schemas/2014/forms/design");
		xmlNamespaceResolver4.Add("mc", "http://schemas.openxmlformats.org/markup-compatibility/2006");
		xmlNamespaceResolver4.Add("v", "clr-namespace:TransportMobileClient.Views;assembly=TransportMobileClient");
		xmlNamespaceResolver4.Add("svg", "clr-namespace:FFImageLoading.Svg.Forms;assembly=FFImageLoading.Svg.Forms");
		xmlNamespaceResolver4.Add("vm", "clr-namespace:TransportMobileClient.ViewModels;assembly=TransportMobileClient");
		xamlServiceProvider4.Add(typeFromHandle8, new XamlTypeResolver(xmlNamespaceResolver4, typeof(SupportPage).GetTypeInfo().Assembly));
		xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(73, 26)));
		object style2 = ((IMarkupExtension)staticResourceExtension2).ProvideValue((IServiceProvider)xamlServiceProvider4);
		imageButton2.Style = (Style)style2;
		imageButton2.SetValue(View.MarginProperty, new Thickness(20.0, 0.0, 20.0, 20.0));
		imageButton2.SetValue(ImageButton.TextProperty, "Отправить лог");
		imageButton2.SetValue(ImageButton.ImageProperty, new Xamarin.Forms.ImageSourceConverter().ConvertFromInvariantString("resource://TransportMobileClient.Resources.SendToSupport.svg"));
		bindingExtension3.Path = "ShowAboutProblemCmd";
		BindingBase binding3 = ((IMarkupExtension<BindingBase>)bindingExtension3).ProvideValue((IServiceProvider)null);
		imageButton2.SetBinding(ImageButton.CommandProperty, binding3);
		grid2.Children.Add(imageButton2);
		grid3.Children.Add(grid2);
		bindingExtension4.Path = "Busy";
		BindingBase binding4 = ((IMarkupExtension<BindingBase>)bindingExtension4).ProvideValue((IServiceProvider)null);
		busy.SetBinding(BindableObject.BindingContextProperty, binding4);
		grid3.Children.Add(busy);
		pageTemplate.Body = grid3;
		supportPage.SetValue(ContentPage.ContentProperty, pageTemplate);
	}

	private void __InitComponentRuntime()
	{
		this.LoadFromXaml(typeof(SupportPage));
	}
}
