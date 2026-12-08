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

[XamlCompilation(XamlCompilationOptions.Compile)]
[XamlFilePath("Views\\RegionSelectionPicker.xaml")]
public class RegionSelectionPicker : Grid
{
	public static readonly BindableProperty SelectedRegionProperty = BindableProperty.Create("SelectedRegion", typeof(RegionVM), typeof(RegionSelectionPicker), null, BindingMode.OneWay, null, (BindableObject bindable, object _, object newValue) =>
	{
		UpdateSelectedRegion((RegionSelectionPicker)bindable, (RegionVM)newValue);
	});

	public static readonly BindableProperty RegionsProperty = BindableProperty.Create("Regions", typeof(List<RegionVM>), typeof(RegionSelectionPicker));

	public static readonly BindableProperty ChooseRegionCommandProperty = BindableProperty.Create("ChooseRegionCommand", typeof(ICommand), typeof(RegionSelectionPicker));

	[GeneratedCode("Xamarin.Forms.Build.Tasks.XamlG", "2.0.0.0")]
	private Grid RegionIdGrid;

	[GeneratedCode("Xamarin.Forms.Build.Tasks.XamlG", "2.0.0.0")]
	private Label RegionId;

	[GeneratedCode("Xamarin.Forms.Build.Tasks.XamlG", "2.0.0.0")]
	private Label RegionName;

	public RegionVM SelectedRegion
	{
		get
		{
			return (RegionVM)GetValue(SelectedRegionProperty);
		}
		set
		{
			SetValue(SelectedRegionProperty, value);
		}
	}

	public List<RegionVM> Regions
	{
		get
		{
			return (List<RegionVM>)GetValue(RegionsProperty);
		}
		set
		{
			SetValue(RegionsProperty, value);
		}
	}

	public ICommand ChooseRegionCommand
	{
		get
		{
			return (ICommand)GetValue(ChooseRegionCommandProperty);
		}
		set
		{
			SetValue(ChooseRegionCommandProperty, value);
		}
	}

	public RegionSelectionPicker()
	{
		InitializeComponent();
		UpdateSelectedRegion(this, null);
	}

	private static void UpdateSelectedRegion(RegionSelectionPicker picker, RegionVM region)
	{
		picker.RegionIdGrid.IsVisible = region != null;
		if (region != null)
		{
			picker.RegionId.Text = region.Id.ToString();
			picker.RegionName.Text = region.Name;
		}
		else
		{
			picker.RegionName.Text = "Выберите регион";
		}
	}

	private void OnTapped(object sender, EventArgs e)
	{
		if (ChooseRegionCommand != null && ChooseRegionCommand.CanExecute(null))
		{
			ChooseRegionCommand.Execute(null);
		}
	}

	[GeneratedCode("Xamarin.Forms.Build.Tasks.XamlG", "2.0.0.0")]
	private void InitializeComponent()
	{
		if (ResourceLoader.IsEnabled && ResourceLoader.CanProvideContentFor(new ResourceLoader.ResourceLoadingQuery
		{
			AssemblyName = typeof(RegionSelectionPicker).GetTypeInfo().Assembly.GetName(),
			ResourcePath = "Views/RegionSelectionPicker.xaml",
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
		VisualDiagnostics.RegisterSourceInfo(staticResourceExtension = new StaticResourceExtension(), new Uri("Views\\RegionSelectionPicker.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 10, 7);
		StaticResourceExtension staticResourceExtension2;
		VisualDiagnostics.RegisterSourceInfo(staticResourceExtension2 = new StaticResourceExtension(), new Uri("Views\\RegionSelectionPicker.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 12, 7);
		TapGestureRecognizer tapGestureRecognizer;
		VisualDiagnostics.RegisterSourceInfo(tapGestureRecognizer = new TapGestureRecognizer(), new Uri("Views\\RegionSelectionPicker.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 14, 6);
		StaticResourceExtension staticResourceExtension3;
		VisualDiagnostics.RegisterSourceInfo(staticResourceExtension3 = new StaticResourceExtension(), new Uri("Views\\RegionSelectionPicker.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 17, 9);
		StaticResourceExtension staticResourceExtension4;
		VisualDiagnostics.RegisterSourceInfo(staticResourceExtension4 = new StaticResourceExtension(), new Uri("Views\\RegionSelectionPicker.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 19, 9);
		ColumnDefinition columnDefinition;
		VisualDiagnostics.RegisterSourceInfo(columnDefinition = new ColumnDefinition(), new Uri("Views\\RegionSelectionPicker.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 21, 8);
		ColumnDefinition columnDefinition2;
		VisualDiagnostics.RegisterSourceInfo(columnDefinition2 = new ColumnDefinition(), new Uri("Views\\RegionSelectionPicker.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 22, 8);
		StaticResourceExtension staticResourceExtension5;
		VisualDiagnostics.RegisterSourceInfo(staticResourceExtension5 = new StaticResourceExtension(), new Uri("Views\\RegionSelectionPicker.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 26, 11);
		Label label;
		VisualDiagnostics.RegisterSourceInfo(label = new Label(), new Uri("Views\\RegionSelectionPicker.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 30, 8);
		Grid grid;
		VisualDiagnostics.RegisterSourceInfo(grid = new Grid(), new Uri("Views\\RegionSelectionPicker.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 25, 6);
		Label label2;
		VisualDiagnostics.RegisterSourceInfo(label2 = new Label(), new Uri("Views\\RegionSelectionPicker.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 36, 6);
		Grid grid2;
		VisualDiagnostics.RegisterSourceInfo(grid2 = new Grid(), new Uri("Views\\RegionSelectionPicker.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 17, 4);
		RegionSelectionPicker regionSelectionPicker;
		VisualDiagnostics.RegisterSourceInfo(regionSelectionPicker = this, new Uri("Views\\RegionSelectionPicker.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 2, 2);
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(regionSelectionPicker) ?? new NameScope());
		NameScope.SetNameScope(regionSelectionPicker, nameScope);
		((INameScope)nameScope).RegisterName("RegionIdGrid", (object)grid);
		if (grid.StyleId == null)
		{
			grid.StyleId = "RegionIdGrid";
		}
		((INameScope)nameScope).RegisterName("RegionId", (object)label);
		if (label.StyleId == null)
		{
			label.StyleId = "RegionId";
		}
		((INameScope)nameScope).RegisterName("RegionName", (object)label2);
		if (label2.StyleId == null)
		{
			label2.StyleId = "RegionName";
		}
		RegionIdGrid = grid;
		RegionId = label;
		RegionName = label2;
		regionSelectionPicker.SetValue(Grid.RowSpacingProperty, 0.0);
		regionSelectionPicker.SetValue(Grid.ColumnSpacingProperty, 0.0);
		staticResourceExtension.Key = "BarBackground";
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 1];
		array[0] = regionSelectionPicker;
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
		xamlServiceProvider.Add(typeFromHandle2, new XamlTypeResolver(xmlNamespaceResolver, typeof(RegionSelectionPicker).GetTypeInfo().Assembly));
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(10, 7)));
		object obj = ((IMarkupExtension)staticResourceExtension).ProvideValue((IServiceProvider)xamlServiceProvider);
		regionSelectionPicker.BackgroundColor = (Color)obj;
		regionSelectionPicker.SetValue(Xamarin.Forms.Layout.PaddingProperty, new Thickness(7.0));
		staticResourceExtension2.Key = "ButtonCornerRadius";
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 1];
		array2[0] = regionSelectionPicker;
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
		xamlServiceProvider2.Add(typeFromHandle4, new XamlTypeResolver(xmlNamespaceResolver2, typeof(RegionSelectionPicker).GetTypeInfo().Assembly));
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(12, 7)));
		object obj2 = ((IMarkupExtension)staticResourceExtension2).ProvideValue((IServiceProvider)xamlServiceProvider2);
		regionSelectionPicker.SetValue(RoundCornersEffect.CornerRadiusProperty, (int)obj2);
		tapGestureRecognizer.Tapped += regionSelectionPicker.OnTapped;
		regionSelectionPicker.GestureRecognizers.Add(tapGestureRecognizer);
		staticResourceExtension3.Key = "BarBackground";
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		Type typeFromHandle5 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 2];
		array3[0] = grid2;
		array3[1] = regionSelectionPicker;
		object service3;
		xamlServiceProvider3.Add(typeFromHandle5, service3 = new SimpleValueTargetProvider(array3, VisualElement.BackgroundColorProperty, nameScope));
		xamlServiceProvider3.Add(typeof(IReferenceProvider), service3);
		Type typeFromHandle6 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver3 = new XmlNamespaceResolver();
		xmlNamespaceResolver3.Add("", "http://xamarin.com/schemas/2014/forms");
		xmlNamespaceResolver3.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver3.Add("mc", "http://schemas.openxmlformats.org/markup-compatibility/2006");
		xmlNamespaceResolver3.Add("d", "http://xamarin.com/schemas/2014/forms/design");
		xmlNamespaceResolver3.Add("v", "clr-namespace:TransportMobileClient.Views;assembly=TransportMobileClient");
		xamlServiceProvider3.Add(typeFromHandle6, new XamlTypeResolver(xmlNamespaceResolver3, typeof(RegionSelectionPicker).GetTypeInfo().Assembly));
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(17, 9)));
		object obj3 = ((IMarkupExtension)staticResourceExtension3).ProvideValue((IServiceProvider)xamlServiceProvider3);
		grid2.BackgroundColor = (Color)obj3;
		grid2.SetValue(Xamarin.Forms.Layout.PaddingProperty, new Thickness(0.0, 1.0, 0.0, 1.0));
		staticResourceExtension4.Key = "ButtonCornerRadius";
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		Type typeFromHandle7 = typeof(IProvideValueTarget);
		object[] array4 = new object[0 + 2];
		array4[0] = grid2;
		array4[1] = regionSelectionPicker;
		object service4;
		xamlServiceProvider4.Add(typeFromHandle7, service4 = new SimpleValueTargetProvider(array4, RoundCornersEffect.CornerRadiusProperty, nameScope));
		xamlServiceProvider4.Add(typeof(IReferenceProvider), service4);
		Type typeFromHandle8 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver4 = new XmlNamespaceResolver();
		xmlNamespaceResolver4.Add("", "http://xamarin.com/schemas/2014/forms");
		xmlNamespaceResolver4.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver4.Add("mc", "http://schemas.openxmlformats.org/markup-compatibility/2006");
		xmlNamespaceResolver4.Add("d", "http://xamarin.com/schemas/2014/forms/design");
		xmlNamespaceResolver4.Add("v", "clr-namespace:TransportMobileClient.Views;assembly=TransportMobileClient");
		xamlServiceProvider4.Add(typeFromHandle8, new XamlTypeResolver(xmlNamespaceResolver4, typeof(RegionSelectionPicker).GetTypeInfo().Assembly));
		xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(19, 9)));
		object obj4 = ((IMarkupExtension)staticResourceExtension4).ProvideValue((IServiceProvider)xamlServiceProvider4);
		grid2.SetValue(RoundCornersEffect.CornerRadiusProperty, (int)obj4);
		columnDefinition.SetValue(ColumnDefinition.WidthProperty, new GridLengthTypeConverter().ConvertFromInvariantString("Auto"));
		((DefinitionCollection<ColumnDefinition>)grid2.GetValue(Grid.ColumnDefinitionsProperty)).Add(columnDefinition);
		columnDefinition2.SetValue(ColumnDefinition.WidthProperty, new GridLengthTypeConverter().ConvertFromInvariantString("*"));
		((DefinitionCollection<ColumnDefinition>)grid2.GetValue(Grid.ColumnDefinitionsProperty)).Add(columnDefinition2);
		grid.SetValue(Grid.ColumnProperty, 0);
		staticResourceExtension5.Key = "MarineBackground";
		XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
		Type typeFromHandle9 = typeof(IProvideValueTarget);
		object[] array5 = new object[0 + 3];
		array5[0] = grid;
		array5[1] = grid2;
		array5[2] = regionSelectionPicker;
		object service5;
		xamlServiceProvider5.Add(typeFromHandle9, service5 = new SimpleValueTargetProvider(array5, VisualElement.BackgroundColorProperty, nameScope));
		xamlServiceProvider5.Add(typeof(IReferenceProvider), service5);
		Type typeFromHandle10 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver5 = new XmlNamespaceResolver();
		xmlNamespaceResolver5.Add("", "http://xamarin.com/schemas/2014/forms");
		xmlNamespaceResolver5.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver5.Add("mc", "http://schemas.openxmlformats.org/markup-compatibility/2006");
		xmlNamespaceResolver5.Add("d", "http://xamarin.com/schemas/2014/forms/design");
		xmlNamespaceResolver5.Add("v", "clr-namespace:TransportMobileClient.Views;assembly=TransportMobileClient");
		xamlServiceProvider5.Add(typeFromHandle10, new XamlTypeResolver(xmlNamespaceResolver5, typeof(RegionSelectionPicker).GetTypeInfo().Assembly));
		xamlServiceProvider5.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(26, 11)));
		object obj5 = ((IMarkupExtension)staticResourceExtension5).ProvideValue((IServiceProvider)xamlServiceProvider5);
		grid.BackgroundColor = (Color)obj5;
		grid.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
		grid.SetValue(RoundCornersEffect.CornerRadiusProperty, 5);
		grid.SetValue(View.MarginProperty, new Thickness(0.0, 0.0, 5.0, 0.0));
		BindableProperty fontSizeProperty = Label.FontSizeProperty;
		FontSizeConverter fontSizeConverter = new FontSizeConverter();
		XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
		Type typeFromHandle11 = typeof(IProvideValueTarget);
		object[] array6 = new object[0 + 4];
		array6[0] = label;
		array6[1] = grid;
		array6[2] = grid2;
		array6[3] = regionSelectionPicker;
		object service6;
		xamlServiceProvider6.Add(typeFromHandle11, service6 = new SimpleValueTargetProvider(array6, Label.FontSizeProperty, nameScope));
		xamlServiceProvider6.Add(typeof(IReferenceProvider), service6);
		Type typeFromHandle12 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver6 = new XmlNamespaceResolver();
		xmlNamespaceResolver6.Add("", "http://xamarin.com/schemas/2014/forms");
		xmlNamespaceResolver6.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver6.Add("mc", "http://schemas.openxmlformats.org/markup-compatibility/2006");
		xmlNamespaceResolver6.Add("d", "http://xamarin.com/schemas/2014/forms/design");
		xmlNamespaceResolver6.Add("v", "clr-namespace:TransportMobileClient.Views;assembly=TransportMobileClient");
		xamlServiceProvider6.Add(typeFromHandle12, new XamlTypeResolver(xmlNamespaceResolver6, typeof(RegionSelectionPicker).GetTypeInfo().Assembly));
		xamlServiceProvider6.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(31, 14)));
		label.SetValue(fontSizeProperty, ((IExtendedTypeConverter)fontSizeConverter).ConvertFromInvariantString("Large", (IServiceProvider)xamlServiceProvider6));
		label.SetValue(VisualElement.WidthRequestProperty, 80.0);
		label.SetValue(Label.HorizontalTextAlignmentProperty, new TextAlignmentConverter().ConvertFromInvariantString("Center"));
		label.SetValue(Label.VerticalTextAlignmentProperty, new TextAlignmentConverter().ConvertFromInvariantString("Center"));
		grid.Children.Add(label);
		grid2.Children.Add(grid);
		label2.SetValue(Grid.ColumnProperty, 1);
		BindableProperty fontSizeProperty2 = Label.FontSizeProperty;
		FontSizeConverter fontSizeConverter2 = new FontSizeConverter();
		XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
		Type typeFromHandle13 = typeof(IProvideValueTarget);
		object[] array7 = new object[0 + 3];
		array7[0] = label2;
		array7[1] = grid2;
		array7[2] = regionSelectionPicker;
		object service7;
		xamlServiceProvider7.Add(typeFromHandle13, service7 = new SimpleValueTargetProvider(array7, Label.FontSizeProperty, nameScope));
		xamlServiceProvider7.Add(typeof(IReferenceProvider), service7);
		Type typeFromHandle14 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver7 = new XmlNamespaceResolver();
		xmlNamespaceResolver7.Add("", "http://xamarin.com/schemas/2014/forms");
		xmlNamespaceResolver7.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver7.Add("mc", "http://schemas.openxmlformats.org/markup-compatibility/2006");
		xmlNamespaceResolver7.Add("d", "http://xamarin.com/schemas/2014/forms/design");
		xmlNamespaceResolver7.Add("v", "clr-namespace:TransportMobileClient.Views;assembly=TransportMobileClient");
		xamlServiceProvider7.Add(typeFromHandle14, new XamlTypeResolver(xmlNamespaceResolver7, typeof(RegionSelectionPicker).GetTypeInfo().Assembly));
		xamlServiceProvider7.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(38, 12)));
		label2.SetValue(fontSizeProperty2, ((IExtendedTypeConverter)fontSizeConverter2).ConvertFromInvariantString("Medium", (IServiceProvider)xamlServiceProvider7));
		label2.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
		grid2.Children.Add(label2);
		regionSelectionPicker.Children.Add(grid2);
	}

	private void __InitComponentRuntime()
	{
		this.LoadFromXaml(typeof(RegionSelectionPicker));
		RegionIdGrid = this.FindByName<Grid>("RegionIdGrid");
		RegionId = this.FindByName<Label>("RegionId");
		RegionName = this.FindByName<Label>("RegionName");
	}
}
