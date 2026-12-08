using System;
using System.CodeDom.Compiler;
using System.Reflection;
using System.Windows.Input;
using FFImageLoading.Svg.Forms;
using Xamarin.Forms;
using Xamarin.Forms.Internals;
using Xamarin.Forms.Xaml;
using Xamarin.Forms.Xaml.Diagnostics;
using Xamarin.Forms.Xaml.Internals;

namespace TransportMobileClient.Views;

[XamlCompilation(XamlCompilationOptions.Compile)]
[XamlFilePath("Views\\ImageButton.xaml")]
public class ImageButton : Grid
{
	private static class Defaults
	{
		public static readonly Thickness ImageMargin = new Thickness(7.0, 0.0, 0.0, 0.0);

		public static readonly Thickness ImageRightMargin = new Thickness(0.0, 0.0, 7.0, 0.0);
	}

	public static readonly BindableProperty ImageProperty = BindableProperty.Create("Image", typeof(ImageSource), typeof(ImageButton), null, BindingMode.OneWay, null, (BindableObject bindable, object _, object newValue) =>
	{
		((ImageButton)bindable).img.Source = (ImageSource)newValue;
	});

	public static readonly BindableProperty ImageMarginProperty = BindableProperty.Create("ImageMargin", typeof(Thickness), typeof(ImageButton), Defaults.ImageMargin, BindingMode.OneWay, null, (BindableObject bindable, object _, object newValue) =>
	{
		((ImageButton)bindable).img.Margin = (Thickness)newValue;
	});

	public static readonly BindableProperty ImageRightProperty = BindableProperty.Create("ImageRight", typeof(ImageSource), typeof(ImageButton), null, BindingMode.OneWay, null, (BindableObject bindable, object _, object newValue) =>
	{
		((ImageButton)bindable).imgRight.Source = (ImageSource)newValue;
	});

	public static readonly BindableProperty IsImageRightVisibleProperty = BindableProperty.Create("IsImageRightVisible", typeof(bool), typeof(ImageButton), false, BindingMode.OneWay, null, (BindableObject bindable, object _, object newValue) =>
	{
		((ImageButton)bindable).imgRight.IsVisible = (bool)newValue;
	});

	public static readonly BindableProperty ImageRightSizeProperty = BindableProperty.Create("ImageRightSizeProperty", typeof(int), typeof(ImageButton), 36, BindingMode.OneWay, null, (BindableObject bindable, object _, object newValue) =>
	{
		((ImageButton)bindable).imgRight.WidthRequest = (int)newValue;
	});

	public static readonly BindableProperty TextProperty = BindableProperty.Create("Text", typeof(string), typeof(ImageButton), null, BindingMode.OneWay, null, (BindableObject bindable, object _, object newValue) =>
	{
		((ImageButton)bindable).lbl.Text = (string)newValue;
	});

	public static readonly BindableProperty CommandProperty = BindableProperty.Create("Command", typeof(ICommand), typeof(ImageButton), null, BindingMode.OneWay, null, OnCommandChanged);

	public static readonly BindableProperty CommandParameterProperty = BindableProperty.Create("CommandParameter", typeof(object), typeof(ImageButton));

	[GeneratedCode("Xamarin.Forms.Build.Tasks.XamlG", "2.0.0.0")]
	private SvgCachedImage img;

	[GeneratedCode("Xamarin.Forms.Build.Tasks.XamlG", "2.0.0.0")]
	private Label lbl;

	[GeneratedCode("Xamarin.Forms.Build.Tasks.XamlG", "2.0.0.0")]
	private SvgCachedImage imgRight;

	public ImageSource Image
	{
		get
		{
			return (ImageSource)GetValue(ImageProperty);
		}
		set
		{
			SetValue(ImageProperty, value);
		}
	}

	public Thickness ImageMargin
	{
		get
		{
			return (Thickness)GetValue(ImageMarginProperty);
		}
		set
		{
			SetValue(ImageMarginProperty, value);
		}
	}

	public ImageSource ImageRight
	{
		get
		{
			return (ImageSource)GetValue(ImageRightProperty);
		}
		set
		{
			SetValue(ImageRightProperty, value);
		}
	}

	public bool IsImageRightVisible
	{
		get
		{
			return (bool)GetValue(IsImageRightVisibleProperty);
		}
		set
		{
			SetValue(IsImageRightVisibleProperty, value);
		}
	}

	public int ImageRightSize
	{
		get
		{
			return (int)GetValue(ImageRightSizeProperty);
		}
		set
		{
			SetValue(ImageRightSizeProperty, value);
		}
	}

	public string Text
	{
		get
		{
			return (string)GetValue(TextProperty);
		}
		set
		{
			SetValue(TextProperty, value);
		}
	}

	public ICommand Command
	{
		get
		{
			return (ICommand)GetValue(CommandProperty);
		}
		set
		{
			SetValue(CommandProperty, value);
		}
	}

	public object CommandParameter
	{
		get
		{
			return GetValue(CommandParameterProperty);
		}
		set
		{
			SetValue(CommandParameterProperty, value);
		}
	}

	public ImageButton()
	{
		InitializeComponent();
		img.Margin = Defaults.ImageMargin;
		imgRight.Margin = Defaults.ImageRightMargin;
	}

	private static void OnCommandChanged(BindableObject bindable, object oldvalue, object newvalue)
	{
		ImageButton imageButton = (ImageButton)bindable;
		if (oldvalue is ICommand command)
		{
			command.CanExecuteChanged -= imageButton.OnCanExecuteChanged;
		}
		if (newvalue is ICommand command2)
		{
			command2.CanExecuteChanged += imageButton.OnCanExecuteChanged;
		}
		imageButton.OnCanExecuteChanged(newvalue, EventArgs.Empty);
	}

	private void OnCanExecuteChanged(object sender, EventArgs e)
	{
		IsEnabled = Command?.CanExecute(CommandParameter) ?? true;
	}

	private void OnTapped(object sender, EventArgs e)
	{
		if (Command != null && Command.CanExecute(CommandParameter))
		{
			Command.Execute(CommandParameter);
		}
	}

	[GeneratedCode("Xamarin.Forms.Build.Tasks.XamlG", "2.0.0.0")]
	private void InitializeComponent()
	{
		if (ResourceLoader.IsEnabled && ResourceLoader.CanProvideContentFor(new ResourceLoader.ResourceLoadingQuery
		{
			AssemblyName = typeof(ImageButton).GetTypeInfo().Assembly.GetName(),
			ResourcePath = "Views/ImageButton.xaml",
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
		VisualDiagnostics.RegisterSourceInfo(staticResourceExtension = new StaticResourceExtension(), new Uri("Views\\ImageButton.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 7, 7);
		TapGestureRecognizer tapGestureRecognizer;
		VisualDiagnostics.RegisterSourceInfo(tapGestureRecognizer = new TapGestureRecognizer(), new Uri("Views\\ImageButton.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 10, 6);
		ColumnDefinition columnDefinition;
		VisualDiagnostics.RegisterSourceInfo(columnDefinition = new ColumnDefinition(), new Uri("Views\\ImageButton.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 14, 6);
		ColumnDefinition columnDefinition2;
		VisualDiagnostics.RegisterSourceInfo(columnDefinition2 = new ColumnDefinition(), new Uri("Views\\ImageButton.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 15, 6);
		ColumnDefinition columnDefinition3;
		VisualDiagnostics.RegisterSourceInfo(columnDefinition3 = new ColumnDefinition(), new Uri("Views\\ImageButton.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 16, 6);
		SvgCachedImage svgCachedImage;
		VisualDiagnostics.RegisterSourceInfo(svgCachedImage = new SvgCachedImage(), new Uri("Views\\ImageButton.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 19, 4);
		Label label;
		VisualDiagnostics.RegisterSourceInfo(label = new Label(), new Uri("Views\\ImageButton.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 23, 4);
		SvgCachedImage svgCachedImage2;
		VisualDiagnostics.RegisterSourceInfo(svgCachedImage2 = new SvgCachedImage(), new Uri("Views\\ImageButton.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 30, 4);
		ImageButton imageButton;
		VisualDiagnostics.RegisterSourceInfo(imageButton = this, new Uri("Views\\ImageButton.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 2, 2);
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(imageButton) ?? new NameScope());
		NameScope.SetNameScope(imageButton, nameScope);
		((INameScope)nameScope).RegisterName("img", (object)svgCachedImage);
		if (svgCachedImage.StyleId == null)
		{
			svgCachedImage.StyleId = "img";
		}
		((INameScope)nameScope).RegisterName("lbl", (object)label);
		if (label.StyleId == null)
		{
			label.StyleId = "lbl";
		}
		((INameScope)nameScope).RegisterName("imgRight", (object)svgCachedImage2);
		if (svgCachedImage2.StyleId == null)
		{
			svgCachedImage2.StyleId = "imgRight";
		}
		img = svgCachedImage;
		lbl = label;
		imgRight = svgCachedImage2;
		staticResourceExtension.Key = "ButtonCornerRadius";
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 1];
		array[0] = imageButton;
		object service;
		xamlServiceProvider.Add(typeFromHandle, service = new SimpleValueTargetProvider(array, RoundCornersEffect.CornerRadiusProperty, nameScope));
		xamlServiceProvider.Add(typeof(IReferenceProvider), service);
		Type typeFromHandle2 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver = new XmlNamespaceResolver();
		xmlNamespaceResolver.Add("", "http://xamarin.com/schemas/2014/forms");
		xmlNamespaceResolver.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver.Add("v", "clr-namespace:TransportMobileClient.Views");
		xmlNamespaceResolver.Add("svg", "clr-namespace:FFImageLoading.Svg.Forms;assembly=FFImageLoading.Svg.Forms");
		xamlServiceProvider.Add(typeFromHandle2, new XamlTypeResolver(xmlNamespaceResolver, typeof(ImageButton).GetTypeInfo().Assembly));
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(7, 7)));
		object obj = ((IMarkupExtension)staticResourceExtension).ProvideValue((IServiceProvider)xamlServiceProvider);
		imageButton.SetValue(RoundCornersEffect.CornerRadiusProperty, (int)obj);
		tapGestureRecognizer.Tapped += imageButton.OnTapped;
		imageButton.GestureRecognizers.Add(tapGestureRecognizer);
		columnDefinition.SetValue(ColumnDefinition.WidthProperty, new GridLengthTypeConverter().ConvertFromInvariantString("Auto"));
		((DefinitionCollection<ColumnDefinition>)imageButton.GetValue(Grid.ColumnDefinitionsProperty)).Add(columnDefinition);
		columnDefinition2.SetValue(ColumnDefinition.WidthProperty, new GridLengthTypeConverter().ConvertFromInvariantString("*"));
		((DefinitionCollection<ColumnDefinition>)imageButton.GetValue(Grid.ColumnDefinitionsProperty)).Add(columnDefinition2);
		columnDefinition3.SetValue(ColumnDefinition.WidthProperty, new GridLengthTypeConverter().ConvertFromInvariantString("Auto"));
		((DefinitionCollection<ColumnDefinition>)imageButton.GetValue(Grid.ColumnDefinitionsProperty)).Add(columnDefinition3);
		svgCachedImage.SetValue(Grid.ColumnProperty, 0);
		svgCachedImage.SetValue(VisualElement.WidthRequestProperty, 36.0);
		svgCachedImage.SetValue(VisualElement.HeightRequestProperty, 36.0);
		svgCachedImage.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
		imageButton.Children.Add(svgCachedImage);
		label.SetValue(Grid.ColumnProperty, 1);
		BindableProperty fontSizeProperty = Label.FontSizeProperty;
		FontSizeConverter fontSizeConverter = new FontSizeConverter();
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 2];
		array2[0] = label;
		array2[1] = imageButton;
		object service2;
		xamlServiceProvider2.Add(typeFromHandle3, service2 = new SimpleValueTargetProvider(array2, Label.FontSizeProperty, nameScope));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), service2);
		Type typeFromHandle4 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver2 = new XmlNamespaceResolver();
		xmlNamespaceResolver2.Add("", "http://xamarin.com/schemas/2014/forms");
		xmlNamespaceResolver2.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver2.Add("v", "clr-namespace:TransportMobileClient.Views");
		xmlNamespaceResolver2.Add("svg", "clr-namespace:FFImageLoading.Svg.Forms;assembly=FFImageLoading.Svg.Forms");
		xamlServiceProvider2.Add(typeFromHandle4, new XamlTypeResolver(xmlNamespaceResolver2, typeof(ImageButton).GetTypeInfo().Assembly));
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(24, 10)));
		label.SetValue(fontSizeProperty, ((IExtendedTypeConverter)fontSizeConverter).ConvertFromInvariantString("Medium", (IServiceProvider)xamlServiceProvider2));
		label.SetValue(Label.FontFamilyProperty, "Bold");
		label.SetValue(Label.TextColorProperty, Color.White);
		label.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
		label.SetValue(View.MarginProperty, new Thickness(0.0, 0.0, 1.0, 0.0));
		imageButton.Children.Add(label);
		svgCachedImage2.SetValue(Grid.ColumnProperty, 2);
		svgCachedImage2.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		svgCachedImage2.SetValue(VisualElement.WidthRequestProperty, 36.0);
		svgCachedImage2.SetValue(VisualElement.HeightRequestProperty, 36.0);
		svgCachedImage2.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
		imageButton.Children.Add(svgCachedImage2);
	}

	private void __InitComponentRuntime()
	{
		this.LoadFromXaml(typeof(ImageButton));
		img = this.FindByName<SvgCachedImage>("img");
		lbl = this.FindByName<Label>("lbl");
		imgRight = this.FindByName<SvgCachedImage>("imgRight");
	}
}
