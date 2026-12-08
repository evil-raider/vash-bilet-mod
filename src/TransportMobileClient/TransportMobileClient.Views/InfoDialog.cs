using System;
using System.CodeDom.Compiler;
using System.Reflection;
using Prism.Commands;
using Prism.Mvvm;
using Prism.Services.Dialogs;
using Prism.Services.Dialogs.Xaml;
using Xamarin.Forms;
using Xamarin.Forms.Internals;
using Xamarin.Forms.Xaml;
using Xamarin.Forms.Xaml.Diagnostics;
using Xamarin.Forms.Xaml.Internals;

namespace TransportMobileClient.Views;

[XamlCompilation(XamlCompilationOptions.Compile)]
[XamlFilePath("Views\\InfoDIalog.xaml")]
public class InfoDialog : Frame, IDialogAware
{
	[GeneratedCode("Xamarin.Forms.Build.Tasks.XamlG", "2.0.0.0")]
	private BoxView ErrorHeaderBox;

	[GeneratedCode("Xamarin.Forms.Build.Tasks.XamlG", "2.0.0.0")]
	private BoxView InfoHeaderBox;

	[GeneratedCode("Xamarin.Forms.Build.Tasks.XamlG", "2.0.0.0")]
	private Label Header;

	[GeneratedCode("Xamarin.Forms.Build.Tasks.XamlG", "2.0.0.0")]
	private Label Message;

	[GeneratedCode("Xamarin.Forms.Build.Tasks.XamlG", "2.0.0.0")]
	private Button CloseButton;

	public event Action<IDialogParameters> RequestClose = delegate
	{
	};

	public InfoDialog()
	{
		InitializeComponent();
		CloseButton.Command = new DelegateCommand(() =>
		{
			RequestClose(null);
		});
	}

	public bool CanCloseDialog()
	{
		return true;
	}

	public void OnDialogClosed()
	{
	}

	public void OnDialogOpened(IDialogParameters parameters)
	{
		parameters.TryGetValue<string>("Message", out var value);
		Message.Text = value;
		parameters.TryGetValue<string>("Header", out var value2);
		Header.Text = value2;
		if (parameters.TryGetValue<bool>("IsErrorMessage", out var value3) & value3)
		{
			ErrorHeaderBox.IsVisible = true;
			InfoHeaderBox.IsVisible = false;
		}
		else
		{
			ErrorHeaderBox.IsVisible = false;
			InfoHeaderBox.IsVisible = true;
		}
	}

	[GeneratedCode("Xamarin.Forms.Build.Tasks.XamlG", "2.0.0.0")]
	private void InitializeComponent()
	{
		if (ResourceLoader.IsEnabled && ResourceLoader.CanProvideContentFor(new ResourceLoader.ResourceLoadingQuery
		{
			AssemblyName = typeof(InfoDialog).GetTypeInfo().Assembly.GetName(),
			ResourcePath = "Views/InfoDIalog.xaml",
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
		VisualDiagnostics.RegisterSourceInfo(staticResourceExtension = new StaticResourceExtension(), new Uri("Views\\InfoDIalog.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 11, 14);
		RowDefinition rowDefinition;
		VisualDiagnostics.RegisterSourceInfo(rowDefinition = new RowDefinition(), new Uri("Views\\InfoDIalog.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 15, 8);
		RowDefinition rowDefinition2;
		VisualDiagnostics.RegisterSourceInfo(rowDefinition2 = new RowDefinition(), new Uri("Views\\InfoDIalog.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 16, 8);
		RowDefinition rowDefinition3;
		VisualDiagnostics.RegisterSourceInfo(rowDefinition3 = new RowDefinition(), new Uri("Views\\InfoDIalog.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 17, 8);
		BoxView boxView;
		VisualDiagnostics.RegisterSourceInfo(boxView = new BoxView(), new Uri("Views\\InfoDIalog.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 20, 6);
		StaticResourceExtension staticResourceExtension2;
		VisualDiagnostics.RegisterSourceInfo(staticResourceExtension2 = new StaticResourceExtension(), new Uri("Views\\InfoDIalog.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 21, 27);
		BoxView boxView2;
		VisualDiagnostics.RegisterSourceInfo(boxView2 = new BoxView(), new Uri("Views\\InfoDIalog.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 21, 6);
		Label label;
		VisualDiagnostics.RegisterSourceInfo(label = new Label(), new Uri("Views\\InfoDIalog.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 22, 6);
		Label label2;
		VisualDiagnostics.RegisterSourceInfo(label2 = new Label(), new Uri("Views\\InfoDIalog.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 28, 6);
		StaticResourceExtension staticResourceExtension3;
		VisualDiagnostics.RegisterSourceInfo(staticResourceExtension3 = new StaticResourceExtension(), new Uri("Views\\InfoDIalog.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 39, 11);
		Button button;
		VisualDiagnostics.RegisterSourceInfo(button = new Button(), new Uri("Views\\InfoDIalog.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 35, 6);
		Grid grid;
		VisualDiagnostics.RegisterSourceInfo(grid = new Grid(), new Uri("Views\\InfoDIalog.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 13, 4);
		InfoDialog infoDialog;
		VisualDiagnostics.RegisterSourceInfo(infoDialog = this, new Uri("Views\\InfoDIalog.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 2, 2);
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(infoDialog) ?? new NameScope());
		NameScope.SetNameScope(infoDialog, nameScope);
		((INameScope)nameScope).RegisterName("ErrorHeaderBox", (object)boxView);
		if (boxView.StyleId == null)
		{
			boxView.StyleId = "ErrorHeaderBox";
		}
		((INameScope)nameScope).RegisterName("InfoHeaderBox", (object)boxView2);
		if (boxView2.StyleId == null)
		{
			boxView2.StyleId = "InfoHeaderBox";
		}
		((INameScope)nameScope).RegisterName("Header", (object)label);
		if (label.StyleId == null)
		{
			label.StyleId = "Header";
		}
		((INameScope)nameScope).RegisterName("Message", (object)label2);
		if (label2.StyleId == null)
		{
			label2.StyleId = "Message";
		}
		((INameScope)nameScope).RegisterName("CloseButton", (object)button);
		if (button.StyleId == null)
		{
			button.StyleId = "CloseButton";
		}
		ErrorHeaderBox = boxView;
		InfoHeaderBox = boxView2;
		Header = label;
		Message = label2;
		CloseButton = button;
		infoDialog.SetValue(ViewModelLocator.AutowireViewModelProperty, new bool?(true));
		infoDialog.SetValue(DialogLayout.RelativeWidthRequestProperty, new double?(0.95));
		staticResourceExtension.Key = "DialogMaskStyle";
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 1];
		array[0] = infoDialog;
		object service;
		xamlServiceProvider.Add(typeFromHandle, service = new SimpleValueTargetProvider(array, DialogLayout.MaskStyleProperty, nameScope));
		xamlServiceProvider.Add(typeof(IReferenceProvider), service);
		Type typeFromHandle2 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver = new XmlNamespaceResolver();
		xmlNamespaceResolver.Add("", "http://xamarin.com/schemas/2014/forms");
		xmlNamespaceResolver.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver.Add("d", "http://xamarin.com/schemas/2014/forms/design");
		xmlNamespaceResolver.Add("mc", "http://schemas.openxmlformats.org/markup-compatibility/2006");
		xmlNamespaceResolver.Add("xaml", "http://prismlibrary.com");
		xamlServiceProvider.Add(typeFromHandle2, new XamlTypeResolver(xmlNamespaceResolver, typeof(InfoDialog).GetTypeInfo().Assembly));
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(11, 14)));
		object value = ((IMarkupExtension)staticResourceExtension).ProvideValue((IServiceProvider)xamlServiceProvider);
		infoDialog.SetValue(DialogLayout.MaskStyleProperty, value);
		infoDialog.SetValue(VisualElement.BackgroundColorProperty, Color.White);
		infoDialog.SetValue(Frame.CornerRadiusProperty, 10f);
		infoDialog.SetValue(Frame.HasShadowProperty, false);
		infoDialog.SetValue(Xamarin.Forms.Layout.PaddingProperty, new Thickness(0.0));
		rowDefinition.SetValue(RowDefinition.HeightProperty, new GridLengthTypeConverter().ConvertFromInvariantString("Auto"));
		((DefinitionCollection<RowDefinition>)grid.GetValue(Grid.RowDefinitionsProperty)).Add(rowDefinition);
		rowDefinition2.SetValue(RowDefinition.HeightProperty, new GridLengthTypeConverter().ConvertFromInvariantString("Auto"));
		((DefinitionCollection<RowDefinition>)grid.GetValue(Grid.RowDefinitionsProperty)).Add(rowDefinition2);
		rowDefinition3.SetValue(RowDefinition.HeightProperty, new GridLengthTypeConverter().ConvertFromInvariantString("Auto"));
		((DefinitionCollection<RowDefinition>)grid.GetValue(Grid.RowDefinitionsProperty)).Add(rowDefinition3);
		boxView.SetValue(Grid.RowProperty, 0);
		boxView.SetValue(BoxView.ColorProperty, new Color(0.250980406999588, 0.250980406999588, 0.250980406999588, 1.0));
		boxView.SetValue(BoxView.CornerRadiusProperty, new CornerRadiusTypeConverter().ConvertFromInvariantString("10,10,0,0"));
		grid.Children.Add(boxView);
		boxView2.SetValue(Grid.RowProperty, 0);
		staticResourceExtension2.Key = "Accent";
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 3];
		array2[0] = boxView2;
		array2[1] = grid;
		array2[2] = infoDialog;
		object service2;
		xamlServiceProvider2.Add(typeFromHandle3, service2 = new SimpleValueTargetProvider(array2, BoxView.ColorProperty, nameScope));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), service2);
		Type typeFromHandle4 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver2 = new XmlNamespaceResolver();
		xmlNamespaceResolver2.Add("", "http://xamarin.com/schemas/2014/forms");
		xmlNamespaceResolver2.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver2.Add("d", "http://xamarin.com/schemas/2014/forms/design");
		xmlNamespaceResolver2.Add("mc", "http://schemas.openxmlformats.org/markup-compatibility/2006");
		xmlNamespaceResolver2.Add("xaml", "http://prismlibrary.com");
		xamlServiceProvider2.Add(typeFromHandle4, new XamlTypeResolver(xmlNamespaceResolver2, typeof(InfoDialog).GetTypeInfo().Assembly));
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(21, 27)));
		object obj = ((IMarkupExtension)staticResourceExtension2).ProvideValue((IServiceProvider)xamlServiceProvider2);
		boxView2.Color = (Color)obj;
		boxView2.SetValue(BoxView.CornerRadiusProperty, new CornerRadiusTypeConverter().ConvertFromInvariantString("10,10,0,0"));
		grid.Children.Add(boxView2);
		label.SetValue(Grid.RowProperty, 0);
		BindableProperty fontSizeProperty = Label.FontSizeProperty;
		FontSizeConverter fontSizeConverter = new FontSizeConverter();
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		Type typeFromHandle5 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 3];
		array3[0] = label;
		array3[1] = grid;
		array3[2] = infoDialog;
		object service3;
		xamlServiceProvider3.Add(typeFromHandle5, service3 = new SimpleValueTargetProvider(array3, Label.FontSizeProperty, nameScope));
		xamlServiceProvider3.Add(typeof(IReferenceProvider), service3);
		Type typeFromHandle6 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver3 = new XmlNamespaceResolver();
		xmlNamespaceResolver3.Add("", "http://xamarin.com/schemas/2014/forms");
		xmlNamespaceResolver3.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver3.Add("d", "http://xamarin.com/schemas/2014/forms/design");
		xmlNamespaceResolver3.Add("mc", "http://schemas.openxmlformats.org/markup-compatibility/2006");
		xmlNamespaceResolver3.Add("xaml", "http://prismlibrary.com");
		xamlServiceProvider3.Add(typeFromHandle6, new XamlTypeResolver(xmlNamespaceResolver3, typeof(InfoDialog).GetTypeInfo().Assembly));
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(23, 10)));
		label.SetValue(fontSizeProperty, ((IExtendedTypeConverter)fontSizeConverter).ConvertFromInvariantString("Large", (IServiceProvider)xamlServiceProvider3));
		label.SetValue(View.MarginProperty, new Thickness(20.0, 5.0));
		label.SetValue(Label.TextColorProperty, Color.White);
		label.SetValue(Label.FontFamilyProperty, "Regular");
		grid.Children.Add(label);
		label2.SetValue(View.MarginProperty, new Thickness(20.0, 0.0, 20.0, 10.0));
		label2.SetValue(Grid.RowProperty, 1);
		BindableProperty fontSizeProperty2 = Label.FontSizeProperty;
		FontSizeConverter fontSizeConverter2 = new FontSizeConverter();
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		Type typeFromHandle7 = typeof(IProvideValueTarget);
		object[] array4 = new object[0 + 3];
		array4[0] = label2;
		array4[1] = grid;
		array4[2] = infoDialog;
		object service4;
		xamlServiceProvider4.Add(typeFromHandle7, service4 = new SimpleValueTargetProvider(array4, Label.FontSizeProperty, nameScope));
		xamlServiceProvider4.Add(typeof(IReferenceProvider), service4);
		Type typeFromHandle8 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver4 = new XmlNamespaceResolver();
		xmlNamespaceResolver4.Add("", "http://xamarin.com/schemas/2014/forms");
		xmlNamespaceResolver4.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver4.Add("d", "http://xamarin.com/schemas/2014/forms/design");
		xmlNamespaceResolver4.Add("mc", "http://schemas.openxmlformats.org/markup-compatibility/2006");
		xmlNamespaceResolver4.Add("xaml", "http://prismlibrary.com");
		xamlServiceProvider4.Add(typeFromHandle8, new XamlTypeResolver(xmlNamespaceResolver4, typeof(InfoDialog).GetTypeInfo().Assembly));
		xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(31, 10)));
		label2.SetValue(fontSizeProperty2, ((IExtendedTypeConverter)fontSizeConverter2).ConvertFromInvariantString("Medium", (IServiceProvider)xamlServiceProvider4));
		label2.SetValue(Label.HorizontalTextAlignmentProperty, new TextAlignmentConverter().ConvertFromInvariantString("Center"));
		label2.SetValue(Label.FontFamilyProperty, "Regular");
		grid.Children.Add(label2);
		button.SetValue(Button.TextProperty, "OK");
		button.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
		button.SetValue(View.MarginProperty, new Thickness(0.0, 0.0, 0.0, 10.0));
		button.SetValue(Grid.RowProperty, 2);
		staticResourceExtension3.Key = "GreenButton";
		XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
		Type typeFromHandle9 = typeof(IProvideValueTarget);
		object[] array5 = new object[0 + 3];
		array5[0] = button;
		array5[1] = grid;
		array5[2] = infoDialog;
		object service5;
		xamlServiceProvider5.Add(typeFromHandle9, service5 = new SimpleValueTargetProvider(array5, VisualElement.StyleProperty, nameScope));
		xamlServiceProvider5.Add(typeof(IReferenceProvider), service5);
		Type typeFromHandle10 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver5 = new XmlNamespaceResolver();
		xmlNamespaceResolver5.Add("", "http://xamarin.com/schemas/2014/forms");
		xmlNamespaceResolver5.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver5.Add("d", "http://xamarin.com/schemas/2014/forms/design");
		xmlNamespaceResolver5.Add("mc", "http://schemas.openxmlformats.org/markup-compatibility/2006");
		xmlNamespaceResolver5.Add("xaml", "http://prismlibrary.com");
		xamlServiceProvider5.Add(typeFromHandle10, new XamlTypeResolver(xmlNamespaceResolver5, typeof(InfoDialog).GetTypeInfo().Assembly));
		xamlServiceProvider5.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(39, 11)));
		object style = ((IMarkupExtension)staticResourceExtension3).ProvideValue((IServiceProvider)xamlServiceProvider5);
		button.Style = (Style)style;
		button.SetValue(VisualElement.HeightRequestProperty, 50.0);
		button.SetValue(VisualElement.WidthRequestProperty, 100.0);
		grid.Children.Add(button);
		infoDialog.SetValue(ContentView.ContentProperty, grid);
	}

	private void __InitComponentRuntime()
	{
		this.LoadFromXaml(typeof(InfoDialog));
		ErrorHeaderBox = this.FindByName<BoxView>("ErrorHeaderBox");
		InfoHeaderBox = this.FindByName<BoxView>("InfoHeaderBox");
		Header = this.FindByName<Label>("Header");
		Message = this.FindByName<Label>("Message");
		CloseButton = this.FindByName<Button>("CloseButton");
	}
}
