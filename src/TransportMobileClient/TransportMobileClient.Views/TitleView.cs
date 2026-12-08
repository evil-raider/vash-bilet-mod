using System;
using System.CodeDom.Compiler;
using System.Reflection;
using FFImageLoading.Forms;
using FFImageLoading.Svg.Forms;
using Xamarin.Forms;
using Xamarin.Forms.Internals;
using Xamarin.Forms.Xaml;
using Xamarin.Forms.Xaml.Diagnostics;
using Xamarin.Forms.Xaml.Internals;

namespace TransportMobileClient.Views;

[XamlFilePath("Views\\TitleView.xaml")]
public class TitleView : Grid
{
	public TitleView()
	{
		InitializeComponent();
	}

	[GeneratedCode("Xamarin.Forms.Build.Tasks.XamlG", "2.0.0.0")]
	private void InitializeComponent()
	{
		if (ResourceLoader.IsEnabled && ResourceLoader.CanProvideContentFor(new ResourceLoader.ResourceLoadingQuery
		{
			AssemblyName = typeof(TitleView).GetTypeInfo().Assembly.GetName(),
			ResourcePath = "Views/TitleView.xaml",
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
		ColumnDefinition columnDefinition;
		VisualDiagnostics.RegisterSourceInfo(columnDefinition = new ColumnDefinition(), new Uri("Views\\TitleView.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 9, 6);
		ColumnDefinition columnDefinition2;
		VisualDiagnostics.RegisterSourceInfo(columnDefinition2 = new ColumnDefinition(), new Uri("Views\\TitleView.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 10, 6);
		ColumnDefinition columnDefinition3;
		VisualDiagnostics.RegisterSourceInfo(columnDefinition3 = new ColumnDefinition(), new Uri("Views\\TitleView.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 11, 6);
		SvgCachedImage svgCachedImage;
		VisualDiagnostics.RegisterSourceInfo(svgCachedImage = new SvgCachedImage(), new Uri("Views\\TitleView.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 17, 4);
		SvgCachedImage svgCachedImage2;
		VisualDiagnostics.RegisterSourceInfo(svgCachedImage2 = new SvgCachedImage(), new Uri("Views\\TitleView.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 22, 4);
		TitleView titleView;
		VisualDiagnostics.RegisterSourceInfo(titleView = this, new Uri("Views\\TitleView.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 2, 2);
		NameScope value = (NameScope)(NameScope.GetNameScope(titleView) ?? new NameScope());
		NameScope.SetNameScope(titleView, value);
		titleView.SetValue(View.HorizontalOptionsProperty, LayoutOptions.FillAndExpand);
		titleView.SetValue(View.VerticalOptionsProperty, LayoutOptions.Start);
		titleView.SetValue(Grid.RowSpacingProperty, 0.0);
		titleView.SetValue(Grid.ColumnSpacingProperty, 0.0);
		columnDefinition.SetValue(ColumnDefinition.WidthProperty, new GridLengthTypeConverter().ConvertFromInvariantString("*"));
		((DefinitionCollection<ColumnDefinition>)titleView.GetValue(Grid.ColumnDefinitionsProperty)).Add(columnDefinition);
		columnDefinition2.SetValue(ColumnDefinition.WidthProperty, new GridLengthTypeConverter().ConvertFromInvariantString("Auto"));
		((DefinitionCollection<ColumnDefinition>)titleView.GetValue(Grid.ColumnDefinitionsProperty)).Add(columnDefinition2);
		columnDefinition3.SetValue(ColumnDefinition.WidthProperty, new GridLengthTypeConverter().ConvertFromInvariantString("Auto"));
		((DefinitionCollection<ColumnDefinition>)titleView.GetValue(Grid.ColumnDefinitionsProperty)).Add(columnDefinition3);
		svgCachedImage.SetValue(Grid.ColumnProperty, 1);
		svgCachedImage.SetValue(VisualElement.WidthRequestProperty, 45.0);
		svgCachedImage.SetValue(VisualElement.HeightRequestProperty, 30.0);
		svgCachedImage.SetValue(CachedImage.SourceProperty, new FFImageLoading.Forms.ImageSourceConverter().ConvertFromInvariantString("resource://TransportMobileClient.Resources.LogoIcon.svg"));
		svgCachedImage.SetValue(View.MarginProperty, new Thickness(0.0));
		titleView.Children.Add(svgCachedImage);
		svgCachedImage2.SetValue(Grid.ColumnProperty, 2);
		svgCachedImage2.SetValue(VisualElement.WidthRequestProperty, 130.0);
		svgCachedImage2.SetValue(VisualElement.HeightRequestProperty, 20.0);
		svgCachedImage2.SetValue(CachedImage.SourceProperty, new FFImageLoading.Forms.ImageSourceConverter().ConvertFromInvariantString("resource://TransportMobileClient.Resources.LogoText.svg"));
		svgCachedImage2.SetValue(View.VerticalOptionsProperty, LayoutOptions.End);
		svgCachedImage2.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Start);
		svgCachedImage2.SetValue(View.MarginProperty, new Thickness(0.0, 0.0, 5.0, 0.0));
		titleView.Children.Add(svgCachedImage2);
	}

	private void __InitComponentRuntime()
	{
		this.LoadFromXaml(typeof(TitleView));
	}
}
