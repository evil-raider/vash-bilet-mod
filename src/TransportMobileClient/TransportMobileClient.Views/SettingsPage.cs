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
[XamlFilePath("Views\\SettingsPage.xaml")]
public class SettingsPage : BaseContentPage
{
	public SettingsPage()
	{
		InitializeComponent();
		TransportMobileClient.Utils.Diag.Write("SettingsPage", $"ctor SettingsPage#{TransportMobileClient.Utils.Diag.Id(this):X}");
	}

	protected override void OnAppearing()
	{
		base.OnAppearing();
		TransportMobileClient.Utils.Diag.Write("SettingsPage", $"OnAppearing SettingsPage#{TransportMobileClient.Utils.Diag.Id(this):X} nav={TransportMobileClient.Utils.Diag.NavStack()}");
	}

	protected override void OnDisappearing()
	{
		base.OnDisappearing();
		TransportMobileClient.Utils.Diag.Write("SettingsPage", $"OnDisappearing SettingsPage#{TransportMobileClient.Utils.Diag.Id(this):X} nav={TransportMobileClient.Utils.Diag.NavStack()}");
	}

	[GeneratedCode("Xamarin.Forms.Build.Tasks.XamlG", "2.0.0.0")]
	private void InitializeComponent()
	{
		if (ResourceLoader.IsEnabled && ResourceLoader.CanProvideContentFor(new ResourceLoader.ResourceLoadingQuery
		{
			AssemblyName = typeof(SettingsPage).GetTypeInfo().Assembly.GetName(),
			ResourcePath = "Views/SettingsPage.xaml",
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
		VisualDiagnostics.RegisterSourceInfo(rowDefinition = new RowDefinition(), new Uri("Views\\SettingsPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 16, 14);
		RowDefinition rowDefinition2;
		VisualDiagnostics.RegisterSourceInfo(rowDefinition2 = new RowDefinition(), new Uri("Views\\SettingsPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 17, 14);
		RowDefinition rowDefinition3;
		VisualDiagnostics.RegisterSourceInfo(rowDefinition3 = new RowDefinition(), new Uri("Views\\SettingsPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 24, 18);
		RowDefinition rowDefinition4;
		VisualDiagnostics.RegisterSourceInfo(rowDefinition4 = new RowDefinition(), new Uri("Views\\SettingsPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 26, 18);
		RowDefinition rowDefinition5;
		VisualDiagnostics.RegisterSourceInfo(rowDefinition5 = new RowDefinition(), new Uri("Views\\SettingsPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 28, 18);
		RowDefinition rowDefinition6;
		VisualDiagnostics.RegisterSourceInfo(rowDefinition6 = new RowDefinition(), new Uri("Views\\SettingsPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 30, 18);
		RowDefinition rowDefinition7;
		VisualDiagnostics.RegisterSourceInfo(rowDefinition7 = new RowDefinition(), new Uri("Views\\SettingsPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 32, 18);
		RowDefinition rowDefinition8;
		VisualDiagnostics.RegisterSourceInfo(rowDefinition8 = new RowDefinition(), new Uri("Views\\SettingsPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 34, 18);
		RowDefinition rowDefinition9;
		VisualDiagnostics.RegisterSourceInfo(rowDefinition9 = new RowDefinition(), new Uri("Views\\SettingsPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 36, 18);
		RowDefinition rowDefinition10;
		VisualDiagnostics.RegisterSourceInfo(rowDefinition10 = new RowDefinition(), new Uri("Views\\SettingsPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 37, 18);
		Label label;
		VisualDiagnostics.RegisterSourceInfo(label = new Label(), new Uri("Views\\SettingsPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 40, 16);
		Label label2;
		VisualDiagnostics.RegisterSourceInfo(label2 = new Label(), new Uri("Views\\SettingsPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 42, 16);
		BindingExtension bindingExtension;
		VisualDiagnostics.RegisterSourceInfo(bindingExtension = new BindingExtension(), new Uri("Views\\SettingsPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 44, 40);
		BindingExtension bindingExtension2;
		VisualDiagnostics.RegisterSourceInfo(bindingExtension2 = new BindingExtension(), new Uri("Views\\SettingsPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 45, 40);
		BindingExtension bindingExtension3;
		VisualDiagnostics.RegisterSourceInfo(bindingExtension3 = new BindingExtension(), new Uri("Views\\SettingsPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 46, 40);
		RegionSelectionPicker regionSelectionPicker;
		VisualDiagnostics.RegisterSourceInfo(regionSelectionPicker = new RegionSelectionPicker(), new Uri("Views\\SettingsPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 43, 16);
		Label label3;
		VisualDiagnostics.RegisterSourceInfo(label3 = new Label(), new Uri("Views\\SettingsPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 48, 16);
		BindingExtension bindingExtension4;
		VisualDiagnostics.RegisterSourceInfo(bindingExtension4 = new BindingExtension(), new Uri("Views\\SettingsPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 50, 38);
		BindingExtension bindingExtension5;
		VisualDiagnostics.RegisterSourceInfo(bindingExtension5 = new BindingExtension(), new Uri("Views\\SettingsPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 51, 38);
		BindingExtension bindingExtension6;
		VisualDiagnostics.RegisterSourceInfo(bindingExtension6 = new BindingExtension(), new Uri("Views\\SettingsPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 52, 38);
		BankSelectionPicker bankSelectionPicker;
		VisualDiagnostics.RegisterSourceInfo(bankSelectionPicker = new BankSelectionPicker(), new Uri("Views\\SettingsPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 49, 16);
		Grid grid;
		VisualDiagnostics.RegisterSourceInfo(grid = new Grid(), new Uri("Views\\SettingsPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 21, 14);
		ScrollView scrollView;
		VisualDiagnostics.RegisterSourceInfo(scrollView = new ScrollView(), new Uri("Views\\SettingsPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 20, 12);
		StaticResourceExtension staticResourceExtension;
		VisualDiagnostics.RegisterSourceInfo(staticResourceExtension = new StaticResourceExtension(), new Uri("Views\\SettingsPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 88, 39);
		BindingExtension bindingExtension7;
		VisualDiagnostics.RegisterSourceInfo(bindingExtension7 = new BindingExtension(), new Uri("Views\\SettingsPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 90, 26);
		ImageButton imageButton;
		VisualDiagnostics.RegisterSourceInfo(imageButton = new ImageButton(), new Uri("Views\\SettingsPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 88, 12);
		Grid grid2;
		VisualDiagnostics.RegisterSourceInfo(grid2 = new Grid(), new Uri("Views\\SettingsPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 14, 10);
		BindingExtension bindingExtension8;
		VisualDiagnostics.RegisterSourceInfo(bindingExtension8 = new BindingExtension(), new Uri("Views\\SettingsPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 94, 17);
		Busy busy;
		VisualDiagnostics.RegisterSourceInfo(busy = new Busy(), new Uri("Views\\SettingsPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 94, 10);
		Grid grid3;
		VisualDiagnostics.RegisterSourceInfo(grid3 = new Grid(), new Uri("Views\\SettingsPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 13, 8);
		PageTemplate pageTemplate;
		VisualDiagnostics.RegisterSourceInfo(pageTemplate = new PageTemplate(), new Uri("Views\\SettingsPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 11, 4);
		SettingsPage settingsPage;
		VisualDiagnostics.RegisterSourceInfo(settingsPage = this, new Uri("Views\\SettingsPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 2, 2);
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(settingsPage) ?? new NameScope());
		NameScope.SetNameScope(settingsPage, nameScope);
		grid2.SetValue(Xamarin.Forms.Layout.PaddingProperty, new Thickness(20.0, 10.0, 20.0, 20.0));
		rowDefinition.SetValue(RowDefinition.HeightProperty, new GridLengthTypeConverter().ConvertFromInvariantString("*"));
		((DefinitionCollection<RowDefinition>)grid2.GetValue(Grid.RowDefinitionsProperty)).Add(rowDefinition);
		rowDefinition2.SetValue(RowDefinition.HeightProperty, new GridLengthTypeConverter().ConvertFromInvariantString("Auto"));
		((DefinitionCollection<RowDefinition>)grid2.GetValue(Grid.RowDefinitionsProperty)).Add(rowDefinition2);
		scrollView.SetValue(Grid.RowProperty, 0);
		rowDefinition3.SetValue(RowDefinition.HeightProperty, new GridLengthTypeConverter().ConvertFromInvariantString("Auto"));
		((DefinitionCollection<RowDefinition>)grid.GetValue(Grid.RowDefinitionsProperty)).Add(rowDefinition3);
		rowDefinition4.SetValue(RowDefinition.HeightProperty, new GridLengthTypeConverter().ConvertFromInvariantString("Auto"));
		((DefinitionCollection<RowDefinition>)grid.GetValue(Grid.RowDefinitionsProperty)).Add(rowDefinition4);
		rowDefinition5.SetValue(RowDefinition.HeightProperty, new GridLengthTypeConverter().ConvertFromInvariantString("Auto"));
		((DefinitionCollection<RowDefinition>)grid.GetValue(Grid.RowDefinitionsProperty)).Add(rowDefinition5);
		rowDefinition6.SetValue(RowDefinition.HeightProperty, new GridLengthTypeConverter().ConvertFromInvariantString("Auto"));
		((DefinitionCollection<RowDefinition>)grid.GetValue(Grid.RowDefinitionsProperty)).Add(rowDefinition6);
		rowDefinition7.SetValue(RowDefinition.HeightProperty, new GridLengthTypeConverter().ConvertFromInvariantString("Auto"));
		((DefinitionCollection<RowDefinition>)grid.GetValue(Grid.RowDefinitionsProperty)).Add(rowDefinition7);
		rowDefinition8.SetValue(RowDefinition.HeightProperty, new GridLengthTypeConverter().ConvertFromInvariantString("Auto"));
		((DefinitionCollection<RowDefinition>)grid.GetValue(Grid.RowDefinitionsProperty)).Add(rowDefinition8);
		rowDefinition9.SetValue(RowDefinition.HeightProperty, new GridLengthTypeConverter().ConvertFromInvariantString("Auto"));
		((DefinitionCollection<RowDefinition>)grid.GetValue(Grid.RowDefinitionsProperty)).Add(rowDefinition9);
		rowDefinition10.SetValue(RowDefinition.HeightProperty, new GridLengthTypeConverter().ConvertFromInvariantString("Auto"));
		((DefinitionCollection<RowDefinition>)grid.GetValue(Grid.RowDefinitionsProperty)).Add(rowDefinition10);
		((DefinitionCollection<RowDefinition>)grid.GetValue(Grid.RowDefinitionsProperty)).Add(new RowDefinition { Height = GridLength.Auto });
		((DefinitionCollection<RowDefinition>)grid.GetValue(Grid.RowDefinitionsProperty)).Add(new RowDefinition { Height = GridLength.Auto });
		((DefinitionCollection<RowDefinition>)grid.GetValue(Grid.RowDefinitionsProperty)).Add(new RowDefinition { Height = GridLength.Auto });
		label.SetValue(Grid.RowProperty, 0);
		label.SetValue(Label.TextProperty, "Настройки");
		BindableProperty fontSizeProperty = Label.FontSizeProperty;
		FontSizeConverter fontSizeConverter = new FontSizeConverter();
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 7];
		array[0] = label;
		array[1] = grid;
		array[2] = scrollView;
		array[3] = grid2;
		array[4] = grid3;
		array[5] = pageTemplate;
		array[6] = settingsPage;
		object service;
		xamlServiceProvider.Add(typeFromHandle, service = new SimpleValueTargetProvider(array, Label.FontSizeProperty, nameScope));
		xamlServiceProvider.Add(typeof(IReferenceProvider), service);
		Type typeFromHandle2 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver = new XmlNamespaceResolver();
		xmlNamespaceResolver.Add("", "http://xamarin.com/schemas/2014/forms");
		xmlNamespaceResolver.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver.Add("mc", "http://schemas.openxmlformats.org/markup-compatibility/2006");
		xmlNamespaceResolver.Add("d", "http://xamarin.com/schemas/2014/forms/design");
		xmlNamespaceResolver.Add("v", "clr-namespace:TransportMobileClient.Views;assembly=TransportMobileClient");
		xmlNamespaceResolver.Add("vm", "clr-namespace:TransportMobileClient.ViewModels;assembly=TransportMobileClient");
		xamlServiceProvider.Add(typeFromHandle2, new XamlTypeResolver(xmlNamespaceResolver, typeof(SettingsPage).GetTypeInfo().Assembly));
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(40, 52)));
		label.SetValue(fontSizeProperty, ((IExtendedTypeConverter)fontSizeConverter).ConvertFromInvariantString("Medium", (IServiceProvider)xamlServiceProvider));
		label.SetValue(Label.FontFamilyProperty, "Bold");
		grid.Children.Add(label);
		label2.SetValue(Grid.RowProperty, 1);
		label2.SetValue(Label.TextProperty, "Ваш регион:");
		BindableProperty fontSizeProperty2 = Label.FontSizeProperty;
		FontSizeConverter fontSizeConverter2 = new FontSizeConverter();
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 7];
		array2[0] = label2;
		array2[1] = grid;
		array2[2] = scrollView;
		array2[3] = grid2;
		array2[4] = grid3;
		array2[5] = pageTemplate;
		array2[6] = settingsPage;
		object service2;
		xamlServiceProvider2.Add(typeFromHandle3, service2 = new SimpleValueTargetProvider(array2, Label.FontSizeProperty, nameScope));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), service2);
		Type typeFromHandle4 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver2 = new XmlNamespaceResolver();
		xmlNamespaceResolver2.Add("", "http://xamarin.com/schemas/2014/forms");
		xmlNamespaceResolver2.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver2.Add("mc", "http://schemas.openxmlformats.org/markup-compatibility/2006");
		xmlNamespaceResolver2.Add("d", "http://xamarin.com/schemas/2014/forms/design");
		xmlNamespaceResolver2.Add("v", "clr-namespace:TransportMobileClient.Views;assembly=TransportMobileClient");
		xmlNamespaceResolver2.Add("vm", "clr-namespace:TransportMobileClient.ViewModels;assembly=TransportMobileClient");
		xamlServiceProvider2.Add(typeFromHandle4, new XamlTypeResolver(xmlNamespaceResolver2, typeof(SettingsPage).GetTypeInfo().Assembly));
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(42, 54)));
		label2.SetValue(fontSizeProperty2, ((IExtendedTypeConverter)fontSizeConverter2).ConvertFromInvariantString("Small", (IServiceProvider)xamlServiceProvider2));
		grid.Children.Add(label2);
		regionSelectionPicker.SetValue(Grid.RowProperty, 2);
		bindingExtension.Path = "Regions";
		BindingBase binding = ((IMarkupExtension<BindingBase>)bindingExtension).ProvideValue((IServiceProvider)null);
		regionSelectionPicker.SetBinding(RegionSelectionPicker.RegionsProperty, binding);
		bindingExtension2.Path = "SelectedRegion";
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)bindingExtension2).ProvideValue((IServiceProvider)null);
		regionSelectionPicker.SetBinding(RegionSelectionPicker.SelectedRegionProperty, binding2);
		bindingExtension3.Path = "ChooseRegionCmd";
		BindingBase binding3 = ((IMarkupExtension<BindingBase>)bindingExtension3).ProvideValue((IServiceProvider)null);
		regionSelectionPicker.SetBinding(RegionSelectionPicker.ChooseRegionCommandProperty, binding3);
		grid.Children.Add(regionSelectionPicker);
		label3.SetValue(Grid.RowProperty, 3);
		label3.SetValue(Label.TextProperty, "Ваш банк для СБП:");
		BindableProperty fontSizeProperty3 = Label.FontSizeProperty;
		FontSizeConverter fontSizeConverter3 = new FontSizeConverter();
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		Type typeFromHandle5 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 7];
		array3[0] = label3;
		array3[1] = grid;
		array3[2] = scrollView;
		array3[3] = grid2;
		array3[4] = grid3;
		array3[5] = pageTemplate;
		array3[6] = settingsPage;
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
		xmlNamespaceResolver3.Add("vm", "clr-namespace:TransportMobileClient.ViewModels;assembly=TransportMobileClient");
		xamlServiceProvider3.Add(typeFromHandle6, new XamlTypeResolver(xmlNamespaceResolver3, typeof(SettingsPage).GetTypeInfo().Assembly));
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(48, 60)));
		label3.SetValue(fontSizeProperty3, ((IExtendedTypeConverter)fontSizeConverter3).ConvertFromInvariantString("Small", (IServiceProvider)xamlServiceProvider3));
		label3.SetValue(View.MarginProperty, new Thickness(0.0, 5.0, 0.0, 0.0));
		grid.Children.Add(label3);
		bankSelectionPicker.SetValue(Grid.RowProperty, 4);
		bindingExtension4.Path = "Banks";
		BindingBase binding4 = ((IMarkupExtension<BindingBase>)bindingExtension4).ProvideValue((IServiceProvider)null);
		bankSelectionPicker.SetBinding(BankSelectionPicker.BanksProperty, binding4);
		bindingExtension5.Path = "SelectedBank";
		BindingBase binding5 = ((IMarkupExtension<BindingBase>)bindingExtension5).ProvideValue((IServiceProvider)null);
		bankSelectionPicker.SetBinding(BankSelectionPicker.SelectedBankProperty, binding5);
		bindingExtension6.Path = "ChooseBankCmd";
		BindingBase binding6 = ((IMarkupExtension<BindingBase>)bindingExtension6).ProvideValue((IServiceProvider)null);
		bankSelectionPicker.SetBinding(BankSelectionPicker.ChooseBankCommandProperty, binding6);
		grid.Children.Add(bankSelectionPicker);

		Label autoUseHeader = new Label
		{
			Text = "Автоиспользование после QR-кода:",
			FontSize = Device.GetNamedSize(NamedSize.Small, typeof(Label)),
			Margin = new Thickness(0.0, 15.0, 0.0, 2.0)
		};
		autoUseHeader.SetValue(Grid.RowProperty, 5);
		grid.Children.Add(autoUseHeader);

		Label autoUseHint = new Label
		{
			Text = "Включите нужные пункты и задайте приоритет (1 — максимальный). После QR сработает первый подходящий.",
			FontSize = Device.GetNamedSize(NamedSize.Micro, typeof(Label)),
			TextColor = Color.Gray,
			Margin = new Thickness(0.0, 0.0, 0.0, 8.0)
		};
		autoUseHint.SetValue(Grid.RowProperty, 6);
		grid.Children.Add(autoUseHint);

		StackLayout autoUseList = new StackLayout
		{
			Spacing = 6.0,
			Margin = new Thickness(0.0, 0.0, 0.0, 10.0)
		};
		autoUseList.SetValue(Grid.RowProperty, 7);
		autoUseList.SetBinding(BindableLayout.ItemsSourceProperty, new Binding("AutoUseOptions"));
		DataTemplate priorityRowTemplate = new DataTemplate(() =>
		{
			Frame card = new Frame
			{
				CornerRadius = 7f,
				HasShadow = false,
				Padding = new Thickness(10.0, 8.0),
				BackgroundColor = Color.FromHex("#D2E5E9"),
				BorderColor = Color.Transparent
			};
			Grid rowGrid = new Grid
			{
				ColumnSpacing = 8.0,
				RowSpacing = 0.0
			};
			rowGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(24.0, GridUnitType.Absolute) });
			rowGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
			rowGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

			Label orderLabel = new Label
			{
				FontFamily = "Bold",
				FontSize = Device.GetNamedSize(NamedSize.Medium, typeof(Label)),
				TextColor = Color.FromHex("#1E7D92"),
				HorizontalTextAlignment = TextAlignment.Center,
				VerticalOptions = LayoutOptions.Center
			};
			orderLabel.SetValue(Grid.ColumnProperty, 0);
			orderLabel.SetBinding(Label.TextProperty, new Binding("OrderNumber"));
			rowGrid.Children.Add(orderLabel);

			StackLayout textStack = new StackLayout
			{
				Spacing = 2.0,
				VerticalOptions = LayoutOptions.Center
			};
			textStack.SetValue(Grid.ColumnProperty, 1);

			Label titleLabel = new Label
			{
				FontFamily = "Bold",
				FontSize = Device.GetNamedSize(NamedSize.Small, typeof(Label)),
				TextColor = Color.Black
			};
			titleLabel.SetBinding(Label.TextProperty, new Binding("Title"));
			textStack.Children.Add(titleLabel);

			Label subLabel = new Label
			{
				FontFamily = "Regular",
				FontSize = Device.GetNamedSize(NamedSize.Micro, typeof(Label)),
				TextColor = Color.FromHex("#555555"),
				MaxLines = 2,
				LineBreakMode = LineBreakMode.TailTruncation
			};
			subLabel.SetBinding(Label.TextProperty, new Binding("Subtitle"));
			textStack.Children.Add(subLabel);

			TapGestureRecognizer rowTap = new TapGestureRecognizer();
			rowTap.SetBinding(TapGestureRecognizer.CommandProperty, new Binding("ToggleCmd"));
			textStack.GestureRecognizers.Add(rowTap);
			rowGrid.Children.Add(textStack);

			StackLayout controlsStack = new StackLayout
			{
				Orientation = StackOrientation.Horizontal,
				Spacing = 4.0,
				VerticalOptions = LayoutOptions.Center
			};
			controlsStack.SetValue(Grid.ColumnProperty, 2);

			Frame upBtn = new Frame
			{
				WidthRequest = 30.0,
				HeightRequest = 30.0,
				CornerRadius = 6f,
				Padding = new Thickness(0.0),
				HasShadow = false,
				BackgroundColor = Color.White,
				VerticalOptions = LayoutOptions.Center,
				Content = new Label
				{
					Text = "▲",
					FontSize = 13.0,
					TextColor = Color.FromHex("#1E7D92"),
					HorizontalTextAlignment = TextAlignment.Center,
					VerticalTextAlignment = TextAlignment.Center
				}
			};
			upBtn.SetBinding(VisualElement.IsVisibleProperty, new Binding("CanMoveUp"));
			TapGestureRecognizer upTap = new TapGestureRecognizer();
			upTap.SetBinding(TapGestureRecognizer.CommandProperty, new Binding("MoveUpCmd"));
			upBtn.GestureRecognizers.Add(upTap);
			controlsStack.Children.Add(upBtn);

			Frame downBtn = new Frame
			{
				WidthRequest = 30.0,
				HeightRequest = 30.0,
				CornerRadius = 6f,
				Padding = new Thickness(0.0),
				HasShadow = false,
				BackgroundColor = Color.White,
				VerticalOptions = LayoutOptions.Center,
				Content = new Label
				{
					Text = "▼",
					FontSize = 13.0,
					TextColor = Color.FromHex("#1E7D92"),
					HorizontalTextAlignment = TextAlignment.Center,
					VerticalTextAlignment = TextAlignment.Center
				}
			};
			downBtn.SetBinding(VisualElement.IsVisibleProperty, new Binding("CanMoveDown"));
			TapGestureRecognizer downTap = new TapGestureRecognizer();
			downTap.SetBinding(TapGestureRecognizer.CommandProperty, new Binding("MoveDownCmd"));
			downBtn.GestureRecognizers.Add(downTap);
			controlsStack.Children.Add(downBtn);

			Switch toggle = new Switch
			{
				OnColor = Color.FromHex("#1E7D92"),
				VerticalOptions = LayoutOptions.Center
			};
			toggle.SetBinding(Switch.IsToggledProperty, new Binding("IsEnabled", BindingMode.TwoWay));
			controlsStack.Children.Add(toggle);

			rowGrid.Children.Add(controlsStack);
			card.Content = rowGrid;
			return card;
		});
		BindableLayout.SetItemTemplate(autoUseList, priorityRowTemplate);
		grid.Children.Add(autoUseList);

		// Row 8: Stage 3 Auto-buy pass priority list
		StackLayout autoBuySection = new StackLayout
		{
			Spacing = 6.0,
			Margin = new Thickness(0.0, 8.0, 0.0, 10.0)
		};
		autoBuySection.SetValue(Grid.RowProperty, 8);
		autoBuySection.Children.Add(new Label
		{
			Text = "Автопокупка проездного (если нет активного):",
			FontSize = Device.GetNamedSize(NamedSize.Small, typeof(Label)),
			Margin = new Thickness(0.0, 4.0, 0.0, 0.0)
		});
		autoBuySection.Children.Add(new Label
		{
			Text = "Если после QR нет подходящего проездного, автоматически купится первый включённый и сразу оплатит поездку.",
			FontSize = Device.GetNamedSize(NamedSize.Micro, typeof(Label)),
			TextColor = Color.Gray
		});
		StackLayout autoBuyList = new StackLayout { Spacing = 6.0 };
		autoBuyList.SetBinding(BindableLayout.ItemsSourceProperty, new Binding("AutoBuyOptions"));
		BindableLayout.SetItemTemplate(autoBuyList, priorityRowTemplate);
		autoBuySection.Children.Add(autoBuyList);
		grid.Children.Add(autoBuySection);

		// Row 9: Dual-mode 1-tap SBP auto-replenishment
		StackLayout sbpAutoSection = new StackLayout
		{
			Spacing = 6.0,
			Margin = new Thickness(0.0, 10.0, 0.0, 14.0)
		};
		sbpAutoSection.SetValue(Grid.RowProperty, 9);

		sbpAutoSection.Children.Add(new Label
		{
			Text = "Автопополнение по СБП (в 1 тап):",
			FontSize = Device.GetNamedSize(NamedSize.Small, typeof(Label)),
			Margin = new Thickness(0.0, 4.0, 0.0, 2.0)
		});

		Frame sbpCard = new Frame
		{
			CornerRadius = 7f,
			HasShadow = false,
			Padding = new Thickness(12.0, 10.0),
			BackgroundColor = Color.FromHex("#D2E5E9")
		};
		StackLayout sbpCardStack = new StackLayout { Spacing = 10.0 };

		Grid sbpToggleRow = new Grid
		{
			ColumnDefinitions = new ColumnDefinitionCollection
			{
				new ColumnDefinition { Width = GridLength.Star },
				new ColumnDefinition { Width = GridLength.Auto }
			}
		};
		Label sbpToggleLabel = new Label
		{
			Text = "Включить автопополнение по СБП",
			FontFamily = "Regular",
			FontSize = Device.GetNamedSize(NamedSize.Small, typeof(Label)),
			TextColor = Color.Black,
			VerticalOptions = LayoutOptions.Center
		};
		sbpToggleLabel.SetValue(Grid.ColumnProperty, 0);
		sbpToggleRow.Children.Add(sbpToggleLabel);

		Switch sbpToggle = new Switch
		{
			OnColor = Color.FromHex("#1E7D92"),
			VerticalOptions = LayoutOptions.Center
		};
		sbpToggle.SetValue(Grid.ColumnProperty, 1);
		sbpToggle.SetBinding(Switch.IsToggledProperty, new Binding("IsSbpAutoReplenishmentEnabled", BindingMode.TwoWay));
		sbpToggleRow.Children.Add(sbpToggle);
		sbpCardStack.Children.Add(sbpToggleRow);

		// Mode selector switch: ByThreshold vs ToPassPriceMultiple
		Grid sbpModeRow = new Grid
		{
			ColumnDefinitions = new ColumnDefinitionCollection
			{
				new ColumnDefinition { Width = GridLength.Star },
				new ColumnDefinition { Width = GridLength.Auto }
			}
		};
		StackLayout sbpModeText = new StackLayout { Spacing = 2.0, VerticalOptions = LayoutOptions.Center };
		sbpModeText.SetValue(Grid.ColumnProperty, 0);
		sbpModeText.Children.Add(new Label
		{
			Text = "Дополнять до ×N цены проездного",
			FontFamily = "Regular",
			FontSize = Device.GetNamedSize(NamedSize.Small, typeof(Label)),
			TextColor = Color.Black
		});
		sbpModeText.Children.Add(new Label
		{
			Text = "Выкл: по порогу баланса · Вкл: до кратной стоимости покупаемого проездного (×1, ×2…)",
			FontSize = Device.GetNamedSize(NamedSize.Micro, typeof(Label)),
			TextColor = Color.FromHex("#444444")
		});
		sbpModeRow.Children.Add(sbpModeText);

		Switch sbpModeSwitch = new Switch
		{
			OnColor = Color.FromHex("#1E7D92"),
			VerticalOptions = LayoutOptions.Center
		};
		sbpModeSwitch.SetValue(Grid.ColumnProperty, 1);
		sbpModeSwitch.SetBinding(Switch.IsToggledProperty, new Binding("IsSbpPassMultipleMode", BindingMode.TwoWay));
		sbpModeRow.Children.Add(sbpModeSwitch);
		sbpCardStack.Children.Add(sbpModeRow);

		// Mode 1 inputs: Threshold + Fixed Amount
		Grid sbpInputsGrid = new Grid
		{
			ColumnSpacing = 10.0,
			ColumnDefinitions = new ColumnDefinitionCollection
			{
				new ColumnDefinition { Width = GridLength.Star },
				new ColumnDefinition { Width = GridLength.Star }
			}
		};
		sbpInputsGrid.SetBinding(VisualElement.IsVisibleProperty, new Binding("IsSbpThresholdMode"));

		StackLayout thresholdCol = new StackLayout { Spacing = 2.0 };
		thresholdCol.SetValue(Grid.ColumnProperty, 0);
		thresholdCol.Children.Add(new Label
		{
			Text = "Порог баланса (₽)",
			FontSize = Device.GetNamedSize(NamedSize.Micro, typeof(Label)),
			TextColor = Color.FromHex("#333333")
		});
		Entry thresholdEntry = new Entry
		{
			Keyboard = Keyboard.Numeric,
			Placeholder = "100",
			BackgroundColor = Color.White,
			TextColor = Color.Black,
			FontSize = Device.GetNamedSize(NamedSize.Small, typeof(Entry))
		};
		thresholdEntry.SetBinding(Entry.TextProperty, new Binding("SbpAutoThresholdText", BindingMode.TwoWay));
		thresholdCol.Children.Add(thresholdEntry);
		sbpInputsGrid.Children.Add(thresholdCol);

		StackLayout amountCol = new StackLayout { Spacing = 2.0 };
		amountCol.SetValue(Grid.ColumnProperty, 1);
		amountCol.Children.Add(new Label
		{
			Text = "Сумма (₽, 10–3000)",
			FontSize = Device.GetNamedSize(NamedSize.Micro, typeof(Label)),
			TextColor = Color.FromHex("#333333")
		});
		Entry amountEntry = new Entry
		{
			Keyboard = Keyboard.Numeric,
			Placeholder = "200",
			BackgroundColor = Color.White,
			TextColor = Color.Black,
			FontSize = Device.GetNamedSize(NamedSize.Small, typeof(Entry))
		};
		amountEntry.SetBinding(Entry.TextProperty, new Binding("SbpAutoAmountText", BindingMode.TwoWay));
		amountCol.Children.Add(amountEntry);
		sbpInputsGrid.Children.Add(amountCol);
		sbpCardStack.Children.Add(sbpInputsGrid);

		// Mode 2 input: Multiplier N
		StackLayout sbpMultiplierBlock = new StackLayout { Spacing = 4.0 };
		sbpMultiplierBlock.SetBinding(VisualElement.IsVisibleProperty, new Binding("IsSbpPassMultipleMode"));
		sbpMultiplierBlock.Children.Add(new Label
		{
			Text = "Кратность стоимости проездного (N, от 1 до 10):",
			FontSize = Device.GetNamedSize(NamedSize.Micro, typeof(Label)),
			TextColor = Color.FromHex("#333333")
		});
		Entry multiplierEntry = new Entry
		{
			Keyboard = Keyboard.Numeric,
			Placeholder = "1",
			BackgroundColor = Color.White,
			TextColor = Color.Black,
			FontSize = Device.GetNamedSize(NamedSize.Small, typeof(Entry))
		};
		multiplierEntry.SetBinding(Entry.TextProperty, new Binding("SbpPassMultiplierText", BindingMode.TwoWay));
		sbpMultiplierBlock.Children.Add(multiplierEntry);
		sbpMultiplierBlock.Children.Add(new Label
		{
			Text = "Если не хватает на автопокупку, счёт дополнится до N × цены проездного. После оплаты в банке проездной купится и применится к QR автоматически.",
			FontSize = Device.GetNamedSize(NamedSize.Micro, typeof(Label)),
			TextColor = Color.FromHex("#444444")
		});
		sbpCardStack.Children.Add(sbpMultiplierBlock);

		sbpCard.Content = sbpCardStack;
		sbpAutoSection.Children.Add(sbpCard);
		grid.Children.Add(sbpAutoSection);

		Frame diagCard = new Frame
		{
			CornerRadius = 8f,
			HasShadow = false,
			Padding = new Thickness(12.0),
			Margin = new Thickness(0.0, 10.0, 0.0, 0.0),
			BackgroundColor = Color.FromHex("#F2F2F2"),
			BorderColor = Color.Transparent
		};
		Grid diagRow = new Grid
		{
			ColumnDefinitions = new ColumnDefinitionCollection
			{
				new ColumnDefinition { Width = GridLength.Star },
				new ColumnDefinition { Width = GridLength.Auto }
			}
		};
		StackLayout diagText = new StackLayout { Spacing = 2.0 };
		diagText.Children.Add(new Label
		{
			Text = "Подробный журнал (диагностика)",
			FontFamily = "Regular",
			FontSize = Device.GetNamedSize(NamedSize.Small, typeof(Label)),
			TextColor = Color.Black
		});
		diagText.Children.Add(new Label
		{
			Text = "Пишет в лог состояние камеры и экранов для поиска ошибок. Включайте только на время отладки.",
			FontSize = Device.GetNamedSize(NamedSize.Micro, typeof(Label)),
			TextColor = Color.FromHex("#444444")
		});
		diagRow.Children.Add(diagText);
		Switch diagSwitch = new Switch
		{
			OnColor = Color.FromHex("#1E7D92"),
			VerticalOptions = LayoutOptions.Center
		};
		diagSwitch.SetValue(Grid.ColumnProperty, 1);
		diagSwitch.SetBinding(Switch.IsToggledProperty, new Binding("IsDiagLoggingEnabled", BindingMode.TwoWay));
		diagRow.Children.Add(diagSwitch);
		diagCard.Content = diagRow;
		diagCard.SetValue(Grid.RowProperty, 10);
		grid.Children.Add(diagCard);

		scrollView.Content = grid;
		grid2.Children.Add(scrollView);
		imageButton.SetValue(Grid.RowProperty, 1);
		staticResourceExtension.Key = "GreenButtonNew";
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		Type typeFromHandle7 = typeof(IProvideValueTarget);
		object[] array4 = new object[0 + 5];
		array4[0] = imageButton;
		array4[1] = grid2;
		array4[2] = grid3;
		array4[3] = pageTemplate;
		array4[4] = settingsPage;
		object service4;
		xamlServiceProvider4.Add(typeFromHandle7, service4 = new SimpleValueTargetProvider(array4, VisualElement.StyleProperty, nameScope));
		xamlServiceProvider4.Add(typeof(IReferenceProvider), service4);
		Type typeFromHandle8 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver4 = new XmlNamespaceResolver();
		xmlNamespaceResolver4.Add("", "http://xamarin.com/schemas/2014/forms");
		xmlNamespaceResolver4.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver4.Add("mc", "http://schemas.openxmlformats.org/markup-compatibility/2006");
		xmlNamespaceResolver4.Add("d", "http://xamarin.com/schemas/2014/forms/design");
		xmlNamespaceResolver4.Add("v", "clr-namespace:TransportMobileClient.Views;assembly=TransportMobileClient");
		xmlNamespaceResolver4.Add("vm", "clr-namespace:TransportMobileClient.ViewModels;assembly=TransportMobileClient");
		xamlServiceProvider4.Add(typeFromHandle8, new XamlTypeResolver(xmlNamespaceResolver4, typeof(SettingsPage).GetTypeInfo().Assembly));
		xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(88, 39)));
		object style = ((IMarkupExtension)staticResourceExtension).ProvideValue((IServiceProvider)xamlServiceProvider4);
		imageButton.Style = (Style)style;
		imageButton.SetValue(ImageButton.TextProperty, "Сохранить");
		bindingExtension7.Path = "SaveCmd";
		BindingBase binding7 = ((IMarkupExtension<BindingBase>)bindingExtension7).ProvideValue((IServiceProvider)null);
		imageButton.SetBinding(ImageButton.CommandProperty, binding7);
		imageButton.SetValue(ImageButton.ImageProperty, new ImageSourceConverter().ConvertFromInvariantString("resource://TransportMobileClient.Resources.Checkmark.svg"));
		grid2.Children.Add(imageButton);
		grid3.Children.Add(grid2);
		bindingExtension8.Path = "Busy";
		BindingBase binding8 = ((IMarkupExtension<BindingBase>)bindingExtension8).ProvideValue((IServiceProvider)null);
		busy.SetBinding(BindableObject.BindingContextProperty, binding8);
		grid3.Children.Add(busy);
		pageTemplate.Body = grid3;
		settingsPage.SetValue(ContentPage.ContentProperty, pageTemplate);
	}

	private void __InitComponentRuntime()
	{
		this.LoadFromXaml(typeof(SettingsPage));
	}
}
