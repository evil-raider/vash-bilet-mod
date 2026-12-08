using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Reflection;
using System.Windows.Input;
using TransportMobileClient.ViewModels;
using Xamarin.Forms;
using Xamarin.Forms.Internals;
using Xamarin.Forms.Xaml;
using Xamarin.Forms.Xaml.Diagnostics;
using Xamarin.Forms.Xaml.Internals;

namespace TransportMobileClient.Views;

[XamlFilePath("Views\\BankSelectionPicker.xaml")]
public class BankSelectionPicker : Grid
{
	public static readonly BindableProperty SelectedBankProperty = BindableProperty.Create("SelectedBank", typeof(BankVM), typeof(BankSelectionPicker), null, BindingMode.OneWay, null, (BindableObject bindable, object _, object newValue) =>
	{
		UpdateSelectedBank((BankSelectionPicker)bindable, (BankVM)newValue);
	});

	public static readonly BindableProperty BanksProperty = BindableProperty.Create("Banks", typeof(List<BankVM>), typeof(BankSelectionPicker));

	public static readonly BindableProperty ChooseBankCommandProperty = BindableProperty.Create("ChooseBankCommand", typeof(ICommand), typeof(BankSelectionPicker));

	[GeneratedCode("Xamarin.Forms.Build.Tasks.XamlG", "2.0.0.0")]
	private Label BankName;

	public BankVM SelectedBank
	{
		get
		{
			return (BankVM)GetValue(SelectedBankProperty);
		}
		set
		{
			SetValue(SelectedBankProperty, value);
		}
	}

	public List<BankVM> Banks
	{
		get
		{
			return (List<BankVM>)GetValue(BanksProperty);
		}
		set
		{
			SetValue(BanksProperty, value);
		}
	}

	public ICommand ChooseBankCommand
	{
		get
		{
			return (ICommand)GetValue(ChooseBankCommandProperty);
		}
		set
		{
			SetValue(ChooseBankCommandProperty, value);
		}
	}

	public BankSelectionPicker()
	{
		InitializeComponent();
		UpdateSelectedBank(this, null);
	}

	private static void UpdateSelectedBank(BankSelectionPicker picker, BankVM bank)
	{
		picker.BankName.Text = ((bank != null) ? bank.Name : "Не выбран");
	}

	private void OnTapped(object sender, EventArgs e)
	{
		if (ChooseBankCommand != null && ChooseBankCommand.CanExecute(null))
		{
			ChooseBankCommand.Execute(null);
		}
	}

	[GeneratedCode("Xamarin.Forms.Build.Tasks.XamlG", "2.0.0.0")]
	private void InitializeComponent()
	{
		if (ResourceLoader.IsEnabled && ResourceLoader.CanProvideContentFor(new ResourceLoader.ResourceLoadingQuery
		{
			AssemblyName = typeof(BankSelectionPicker).GetTypeInfo().Assembly.GetName(),
			ResourcePath = "Views/BankSelectionPicker.xaml",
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
		VisualDiagnostics.RegisterSourceInfo(staticResourceExtension = new StaticResourceExtension(), new Uri("Views\\BankSelectionPicker.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 10, 7);
		StaticResourceExtension staticResourceExtension2;
		VisualDiagnostics.RegisterSourceInfo(staticResourceExtension2 = new StaticResourceExtension(), new Uri("Views\\BankSelectionPicker.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 12, 7);
		TapGestureRecognizer tapGestureRecognizer;
		VisualDiagnostics.RegisterSourceInfo(tapGestureRecognizer = new TapGestureRecognizer(), new Uri("Views\\BankSelectionPicker.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 14, 6);
		Label label;
		VisualDiagnostics.RegisterSourceInfo(label = new Label(), new Uri("Views\\BankSelectionPicker.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 17, 4);
		BankSelectionPicker bankSelectionPicker;
		VisualDiagnostics.RegisterSourceInfo(bankSelectionPicker = this, new Uri("Views\\BankSelectionPicker.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 2, 2);
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(bankSelectionPicker) ?? new NameScope());
		NameScope.SetNameScope(bankSelectionPicker, nameScope);
		((INameScope)nameScope).RegisterName("BankName", (object)label);
		if (label.StyleId == null)
		{
			label.StyleId = "BankName";
		}
		BankName = label;
		bankSelectionPicker.SetValue(Grid.RowSpacingProperty, 0.0);
		bankSelectionPicker.SetValue(Grid.ColumnSpacingProperty, 0.0);
		staticResourceExtension.Key = "BarBackground";
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 1];
		array[0] = bankSelectionPicker;
		object service;
		xamlServiceProvider.Add(typeFromHandle, service = new SimpleValueTargetProvider(array, VisualElement.BackgroundColorProperty, nameScope));
		xamlServiceProvider.Add(typeof(IReferenceProvider), service);
		Type typeFromHandle2 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver = new XmlNamespaceResolver();
		xmlNamespaceResolver.Add("", "http://xamarin.com/schemas/2014/forms");
		xmlNamespaceResolver.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver.Add("mc", "http://schemas.openxmlformats.org/markup-compatibility/2006");
		xmlNamespaceResolver.Add("d", "http://xamarin.com/schemas/2014/forms/design");
		xmlNamespaceResolver.Add("v", "clr-namespace:TransportMobileClient.Views;assembly=TransportMobileClient");
		xamlServiceProvider.Add(typeFromHandle2, new XamlTypeResolver(xmlNamespaceResolver, typeof(BankSelectionPicker).GetTypeInfo().Assembly));
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(10, 7)));
		object obj = ((IMarkupExtension)staticResourceExtension).ProvideValue((IServiceProvider)xamlServiceProvider);
		bankSelectionPicker.BackgroundColor = (Color)obj;
		bankSelectionPicker.SetValue(Xamarin.Forms.Layout.PaddingProperty, new Thickness(7.0, 10.0, 7.0, 10.0));
		staticResourceExtension2.Key = "ButtonCornerRadius";
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 1];
		array2[0] = bankSelectionPicker;
		object service2;
		xamlServiceProvider2.Add(typeFromHandle3, service2 = new SimpleValueTargetProvider(array2, RoundCornersEffect.CornerRadiusProperty, nameScope));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), service2);
		Type typeFromHandle4 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver2 = new XmlNamespaceResolver();
		xmlNamespaceResolver2.Add("", "http://xamarin.com/schemas/2014/forms");
		xmlNamespaceResolver2.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver2.Add("mc", "http://schemas.openxmlformats.org/markup-compatibility/2006");
		xmlNamespaceResolver2.Add("d", "http://xamarin.com/schemas/2014/forms/design");
		xmlNamespaceResolver2.Add("v", "clr-namespace:TransportMobileClient.Views;assembly=TransportMobileClient");
		xamlServiceProvider2.Add(typeFromHandle4, new XamlTypeResolver(xmlNamespaceResolver2, typeof(BankSelectionPicker).GetTypeInfo().Assembly));
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(12, 7)));
		object obj2 = ((IMarkupExtension)staticResourceExtension2).ProvideValue((IServiceProvider)xamlServiceProvider2);
		bankSelectionPicker.SetValue(RoundCornersEffect.CornerRadiusProperty, (int)obj2);
		tapGestureRecognizer.Tapped += bankSelectionPicker.OnTapped;
		bankSelectionPicker.GestureRecognizers.Add(tapGestureRecognizer);
		BindableProperty fontSizeProperty = Label.FontSizeProperty;
		FontSizeConverter fontSizeConverter = new FontSizeConverter();
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		Type typeFromHandle5 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 2];
		array3[0] = label;
		array3[1] = bankSelectionPicker;
		object service3;
		xamlServiceProvider3.Add(typeFromHandle5, service3 = new SimpleValueTargetProvider(array3, Label.FontSizeProperty, nameScope));
		xamlServiceProvider3.Add(typeof(IReferenceProvider), service3);
		Type typeFromHandle6 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver3 = new XmlNamespaceResolver();
		xmlNamespaceResolver3.Add("", "http://xamarin.com/schemas/2014/forms");
		xmlNamespaceResolver3.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver3.Add("mc", "http://schemas.openxmlformats.org/markup-compatibility/2006");
		xmlNamespaceResolver3.Add("d", "http://xamarin.com/schemas/2014/forms/design");
		xmlNamespaceResolver3.Add("v", "clr-namespace:TransportMobileClient.Views;assembly=TransportMobileClient");
		xamlServiceProvider3.Add(typeFromHandle6, new XamlTypeResolver(xmlNamespaceResolver3, typeof(BankSelectionPicker).GetTypeInfo().Assembly));
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(18, 10)));
		label.SetValue(fontSizeProperty, ((IExtendedTypeConverter)fontSizeConverter).ConvertFromInvariantString("Medium", (IServiceProvider)xamlServiceProvider3));
		label.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
		bankSelectionPicker.Children.Add(label);
	}

	private void __InitComponentRuntime()
	{
		this.LoadFromXaml(typeof(BankSelectionPicker));
		BankName = this.FindByName<Label>("BankName");
	}
}
