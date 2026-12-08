using System;
using System.CodeDom.Compiler;
using System.Reflection;
using System.Windows.Input;
using TransportMobileClient.Controls;
using TransportMobileClient.ViewModels;
using Xamarin.Forms;
using Xamarin.Forms.Internals;
using Xamarin.Forms.Xaml;
using Xamarin.Forms.Xaml.Diagnostics;
using Xamarin.Forms.Xaml.Internals;

namespace TransportMobileClient.Views;

[XamlCompilation(XamlCompilationOptions.Compile)]
[XamlFilePath("Views\\AccountClosingPage.xaml")]
public class AccountClosingPage : BaseContentPage
{
	public AccountClosingPage()
	{
		InitializeComponent();
	}

	[GeneratedCode("Xamarin.Forms.Build.Tasks.XamlG", "2.0.0.0")]
	private void InitializeComponent()
	{
		if (ResourceLoader.IsEnabled && ResourceLoader.CanProvideContentFor(new ResourceLoader.ResourceLoadingQuery
		{
			AssemblyName = typeof(AccountClosingPage).GetTypeInfo().Assembly.GetName(),
			ResourcePath = "Views/AccountClosingPage.xaml",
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
		VisualDiagnostics.RegisterSourceInfo(rowDefinition = new RowDefinition(), new Uri("Views\\AccountClosingPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 17, 14);
		RowDefinition rowDefinition2;
		VisualDiagnostics.RegisterSourceInfo(rowDefinition2 = new RowDefinition(), new Uri("Views\\AccountClosingPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 18, 14);
		RowDefinition rowDefinition3;
		VisualDiagnostics.RegisterSourceInfo(rowDefinition3 = new RowDefinition(), new Uri("Views\\AccountClosingPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 19, 14);
		RowDefinition rowDefinition4;
		VisualDiagnostics.RegisterSourceInfo(rowDefinition4 = new RowDefinition(), new Uri("Views\\AccountClosingPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 20, 14);
		Label label;
		VisualDiagnostics.RegisterSourceInfo(label = new Label(), new Uri("Views\\AccountClosingPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 23, 12);
		Span span;
		VisualDiagnostics.RegisterSourceInfo(span = new Span(), new Uri("Views\\AccountClosingPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 28, 18);
		Span span2;
		VisualDiagnostics.RegisterSourceInfo(span2 = new Span(), new Uri("Views\\AccountClosingPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 31, 18);
		Span span3;
		VisualDiagnostics.RegisterSourceInfo(span3 = new Span(), new Uri("Views\\AccountClosingPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 32, 18);
		Span span4;
		VisualDiagnostics.RegisterSourceInfo(span4 = new Span(), new Uri("Views\\AccountClosingPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 33, 18);
		FormattedString formattedString;
		VisualDiagnostics.RegisterSourceInfo(formattedString = new FormattedString(), new Uri("Views\\AccountClosingPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 27, 16);
		Label label2;
		VisualDiagnostics.RegisterSourceInfo(label2 = new Label(), new Uri("Views\\AccountClosingPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 25, 12);
		StaticResourceExtension staticResourceExtension;
		VisualDiagnostics.RegisterSourceInfo(staticResourceExtension = new StaticResourceExtension(), new Uri("Views\\AccountClosingPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 55, 39);
		BindingExtension bindingExtension;
		VisualDiagnostics.RegisterSourceInfo(bindingExtension = new BindingExtension(), new Uri("Views\\AccountClosingPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 58, 26);
		ImageButton imageButton;
		VisualDiagnostics.RegisterSourceInfo(imageButton = new ImageButton(), new Uri("Views\\AccountClosingPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 55, 12);
		Grid grid;
		VisualDiagnostics.RegisterSourceInfo(grid = new Grid(), new Uri("Views\\AccountClosingPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 15, 10);
		BindingExtension bindingExtension2;
		VisualDiagnostics.RegisterSourceInfo(bindingExtension2 = new BindingExtension(), new Uri("Views\\AccountClosingPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 61, 17);
		Busy busy;
		VisualDiagnostics.RegisterSourceInfo(busy = new Busy(), new Uri("Views\\AccountClosingPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 61, 10);
		KeyboardView keyboardView;
		VisualDiagnostics.RegisterSourceInfo(keyboardView = new KeyboardView(), new Uri("Views\\AccountClosingPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 14, 8);
		PageTemplate pageTemplate;
		VisualDiagnostics.RegisterSourceInfo(pageTemplate = new PageTemplate(), new Uri("Views\\AccountClosingPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 12, 4);
		AccountClosingPage accountClosingPage;
		VisualDiagnostics.RegisterSourceInfo(accountClosingPage = this, new Uri("Views\\AccountClosingPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 2, 2);
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(accountClosingPage) ?? new NameScope());
		NameScope.SetNameScope(accountClosingPage, nameScope);
		keyboardView.SetValue(View.VerticalOptionsProperty, LayoutOptions.FillAndExpand);
		grid.SetValue(Grid.RowSpacingProperty, 10.0);
		grid.SetValue(Xamarin.Forms.Layout.PaddingProperty, new Thickness(20.0, 10.0, 20.0, 20.0));
		rowDefinition.SetValue(RowDefinition.HeightProperty, new GridLengthTypeConverter().ConvertFromInvariantString("Auto"));
		((DefinitionCollection<RowDefinition>)grid.GetValue(Grid.RowDefinitionsProperty)).Add(rowDefinition);
		rowDefinition2.SetValue(RowDefinition.HeightProperty, new GridLengthTypeConverter().ConvertFromInvariantString("Auto"));
		((DefinitionCollection<RowDefinition>)grid.GetValue(Grid.RowDefinitionsProperty)).Add(rowDefinition2);
		rowDefinition3.SetValue(RowDefinition.HeightProperty, new GridLengthTypeConverter().ConvertFromInvariantString("*"));
		((DefinitionCollection<RowDefinition>)grid.GetValue(Grid.RowDefinitionsProperty)).Add(rowDefinition3);
		rowDefinition4.SetValue(RowDefinition.HeightProperty, new GridLengthTypeConverter().ConvertFromInvariantString("Auto"));
		((DefinitionCollection<RowDefinition>)grid.GetValue(Grid.RowDefinitionsProperty)).Add(rowDefinition4);
		label.SetValue(Grid.RowProperty, 0);
		label.SetValue(Label.TextProperty, "Закрытие аккаунта");
		BindableProperty fontSizeProperty = Label.FontSizeProperty;
		FontSizeConverter fontSizeConverter = new FontSizeConverter();
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 5];
		array[0] = label;
		array[1] = grid;
		array[2] = keyboardView;
		array[3] = pageTemplate;
		array[4] = accountClosingPage;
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
		xmlNamespaceResolver.Add("controls", "clr-namespace:TransportMobileClient.Controls;assembly=TransportMobileClient");
		xmlNamespaceResolver.Add("vm", "clr-namespace:TransportMobileClient.ViewModels;assembly=TransportMobileClient");
		xamlServiceProvider.Add(typeFromHandle2, new XamlTypeResolver(xmlNamespaceResolver, typeof(AccountClosingPage).GetTypeInfo().Assembly));
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(23, 56)));
		label.SetValue(fontSizeProperty, ((IExtendedTypeConverter)fontSizeConverter).ConvertFromInvariantString("Medium", (IServiceProvider)xamlServiceProvider));
		label.SetValue(Label.FontFamilyProperty, "Bold");
		label.SetValue(View.MarginProperty, new Thickness(3.0, 15.0, 3.0, 12.0));
		grid.Children.Add(label);
		label2.SetValue(Grid.RowProperty, 1);
		BindableProperty fontSizeProperty2 = Span.FontSizeProperty;
		FontSizeConverter fontSizeConverter2 = new FontSizeConverter();
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 7];
		array2[0] = span;
		array2[1] = formattedString;
		array2[2] = label2;
		array2[3] = grid;
		array2[4] = keyboardView;
		array2[5] = pageTemplate;
		array2[6] = accountClosingPage;
		object service2;
		xamlServiceProvider2.Add(typeFromHandle3, service2 = new SimpleValueTargetProvider(array2, Span.FontSizeProperty, nameScope));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), service2);
		Type typeFromHandle4 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver2 = new XmlNamespaceResolver();
		xmlNamespaceResolver2.Add("", "http://xamarin.com/schemas/2014/forms");
		xmlNamespaceResolver2.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver2.Add("d", "http://xamarin.com/schemas/2014/forms/design");
		xmlNamespaceResolver2.Add("mc", "http://schemas.openxmlformats.org/markup-compatibility/2006");
		xmlNamespaceResolver2.Add("v", "clr-namespace:TransportMobileClient.Views;assembly=TransportMobileClient");
		xmlNamespaceResolver2.Add("controls", "clr-namespace:TransportMobileClient.Controls;assembly=TransportMobileClient");
		xmlNamespaceResolver2.Add("vm", "clr-namespace:TransportMobileClient.ViewModels;assembly=TransportMobileClient");
		xamlServiceProvider2.Add(typeFromHandle4, new XamlTypeResolver(xmlNamespaceResolver2, typeof(AccountClosingPage).GetTypeInfo().Assembly));
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(28, 23)));
		span.SetValue(fontSizeProperty2, ((IExtendedTypeConverter)fontSizeConverter2).ConvertFromInvariantString("Medium", (IServiceProvider)xamlServiceProvider2));
		span.SetValue(Span.FontFamilyProperty, "Regular");
		span.SetValue(Span.TextProperty, "При закрытии аккаунта все средства со счета приложения будут переведены в счет пополнения номера телефона, указанного при регистрации, за вычетом комиссии банка.");
		formattedString.Spans.Add(span);
		span2.SetValue(Span.TextProperty, "\n");
		formattedString.Spans.Add(span2);
		span3.SetValue(Span.TextProperty, "\n");
		formattedString.Spans.Add(span3);
		BindableProperty fontSizeProperty3 = Span.FontSizeProperty;
		FontSizeConverter fontSizeConverter3 = new FontSizeConverter();
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		Type typeFromHandle5 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 7];
		array3[0] = span4;
		array3[1] = formattedString;
		array3[2] = label2;
		array3[3] = grid;
		array3[4] = keyboardView;
		array3[5] = pageTemplate;
		array3[6] = accountClosingPage;
		object service3;
		xamlServiceProvider3.Add(typeFromHandle5, service3 = new SimpleValueTargetProvider(array3, Span.FontSizeProperty, nameScope));
		xamlServiceProvider3.Add(typeof(IReferenceProvider), service3);
		Type typeFromHandle6 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver3 = new XmlNamespaceResolver();
		xmlNamespaceResolver3.Add("", "http://xamarin.com/schemas/2014/forms");
		xmlNamespaceResolver3.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver3.Add("d", "http://xamarin.com/schemas/2014/forms/design");
		xmlNamespaceResolver3.Add("mc", "http://schemas.openxmlformats.org/markup-compatibility/2006");
		xmlNamespaceResolver3.Add("v", "clr-namespace:TransportMobileClient.Views;assembly=TransportMobileClient");
		xmlNamespaceResolver3.Add("controls", "clr-namespace:TransportMobileClient.Controls;assembly=TransportMobileClient");
		xmlNamespaceResolver3.Add("vm", "clr-namespace:TransportMobileClient.ViewModels;assembly=TransportMobileClient");
		xamlServiceProvider3.Add(typeFromHandle6, new XamlTypeResolver(xmlNamespaceResolver3, typeof(AccountClosingPage).GetTypeInfo().Assembly));
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(33, 23)));
		span4.SetValue(fontSizeProperty3, ((IExtendedTypeConverter)fontSizeConverter3).ConvertFromInvariantString("Medium", (IServiceProvider)xamlServiceProvider3));
		span4.SetValue(Span.FontFamilyProperty, "Bold");
		span4.SetValue(Span.TextProperty, "Внимание! Приложение будет автоматически заблокировано. Вы больше не сможете им пользоваться на данном номере.");
		formattedString.Spans.Add(span4);
		label2.SetValue(Label.FormattedTextProperty, formattedString);
		grid.Children.Add(label2);
		imageButton.SetValue(Grid.RowProperty, 3);
		staticResourceExtension.Key = "RedButtonNew";
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		Type typeFromHandle7 = typeof(IProvideValueTarget);
		object[] array4 = new object[0 + 5];
		array4[0] = imageButton;
		array4[1] = grid;
		array4[2] = keyboardView;
		array4[3] = pageTemplate;
		array4[4] = accountClosingPage;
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
		xmlNamespaceResolver4.Add("controls", "clr-namespace:TransportMobileClient.Controls;assembly=TransportMobileClient");
		xmlNamespaceResolver4.Add("vm", "clr-namespace:TransportMobileClient.ViewModels;assembly=TransportMobileClient");
		xamlServiceProvider4.Add(typeFromHandle8, new XamlTypeResolver(xmlNamespaceResolver4, typeof(AccountClosingPage).GetTypeInfo().Assembly));
		xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(55, 39)));
		object style = ((IMarkupExtension)staticResourceExtension).ProvideValue((IServiceProvider)xamlServiceProvider4);
		imageButton.Style = (Style)style;
		imageButton.SetValue(ImageButton.TextProperty, "Закрыть аккаунт");
		imageButton.SetValue(ImageButton.ImageProperty, new ImageSourceConverter().ConvertFromInvariantString("resource://TransportMobileClient.Resources.Checkmark.svg"));
		bindingExtension.Path = "SendCmd";
		BindingBase binding = ((IMarkupExtension<BindingBase>)bindingExtension).ProvideValue((IServiceProvider)null);
		imageButton.SetBinding(ImageButton.CommandProperty, binding);
		grid.Children.Add(imageButton);
		keyboardView.Children.Add(grid);
		bindingExtension2.Path = "Busy";
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)bindingExtension2).ProvideValue((IServiceProvider)null);
		busy.SetBinding(BindableObject.BindingContextProperty, binding2);
		keyboardView.Children.Add(busy);
		pageTemplate.Body = keyboardView;
		accountClosingPage.SetValue(ContentPage.ContentProperty, pageTemplate);
	}

	private void __InitComponentRuntime()
	{
		this.LoadFromXaml(typeof(AccountClosingPage));
	}
}
