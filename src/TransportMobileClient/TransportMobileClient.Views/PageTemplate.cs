using System;
using System.CodeDom.Compiler;
using System.Reflection;
using Xamarin.Forms;
using Xamarin.Forms.Internals;
using Xamarin.Forms.Xaml;
using Xamarin.Forms.Xaml.Diagnostics;
using Xamarin.Forms.Xaml.Internals;

namespace TransportMobileClient.Views;

[ContentProperty("Child")]
[XamlCompilation(XamlCompilationOptions.Compile)]
[XamlFilePath("Views\\PageTemplate.xaml")]
public class PageTemplate : ContentView
{
	[GeneratedCode("Xamarin.Forms.Build.Tasks.XamlG", "2.0.0.0")]
	private ContentView BodyContent;

	public View Body
	{
		get
		{
			return BodyContent.Content;
		}
		set
		{
			BodyContent.Content = value;
		}
	}

	public PageTemplate()
	{
		InitializeComponent();
	}

	[GeneratedCode("Xamarin.Forms.Build.Tasks.XamlG", "2.0.0.0")]
	private void InitializeComponent()
	{
		if (ResourceLoader.IsEnabled && ResourceLoader.CanProvideContentFor(new ResourceLoader.ResourceLoadingQuery
		{
			AssemblyName = typeof(PageTemplate).GetTypeInfo().Assembly.GetName(),
			ResourcePath = "Views/PageTemplate.xaml",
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
		VisualDiagnostics.RegisterSourceInfo(rowDefinition = new RowDefinition(), new Uri("Views\\PageTemplate.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 9, 10);
		RowDefinition rowDefinition2;
		VisualDiagnostics.RegisterSourceInfo(rowDefinition2 = new RowDefinition(), new Uri("Views\\PageTemplate.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 10, 10);
		StaticResourceExtension staticResourceExtension;
		VisualDiagnostics.RegisterSourceInfo(staticResourceExtension = new StaticResourceExtension(), new Uri("Views\\PageTemplate.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 13, 29);
		BoxView boxView;
		VisualDiagnostics.RegisterSourceInfo(boxView = new BoxView(), new Uri("Views\\PageTemplate.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 13, 8);
		ContentView contentView;
		VisualDiagnostics.RegisterSourceInfo(contentView = new ContentView(), new Uri("Views\\PageTemplate.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 15, 8);
		Grid grid;
		VisualDiagnostics.RegisterSourceInfo(grid = new Grid(), new Uri("Views\\PageTemplate.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 7, 6);
		PageTemplate pageTemplate;
		VisualDiagnostics.RegisterSourceInfo(pageTemplate = this, new Uri("Views\\PageTemplate.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 2, 2);
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(pageTemplate) ?? new NameScope());
		NameScope.SetNameScope(pageTemplate, nameScope);
		((INameScope)nameScope).RegisterName("BodyContent", (object)contentView);
		if (contentView.StyleId == null)
		{
			contentView.StyleId = "BodyContent";
		}
		BodyContent = contentView;
		grid.SetValue(Grid.RowSpacingProperty, 0.0);
		rowDefinition.SetValue(RowDefinition.HeightProperty, new GridLengthTypeConverter().ConvertFromInvariantString("Auto"));
		((DefinitionCollection<RowDefinition>)grid.GetValue(Grid.RowDefinitionsProperty)).Add(rowDefinition);
		rowDefinition2.SetValue(RowDefinition.HeightProperty, new GridLengthTypeConverter().ConvertFromInvariantString("*"));
		((DefinitionCollection<RowDefinition>)grid.GetValue(Grid.RowDefinitionsProperty)).Add(rowDefinition2);
		boxView.SetValue(Grid.RowProperty, 0);
		staticResourceExtension.Key = "BarSeparator";
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 3];
		array[0] = boxView;
		array[1] = grid;
		array[2] = pageTemplate;
		object service;
		xamlServiceProvider.Add(typeFromHandle, service = new SimpleValueTargetProvider(array, VisualElement.StyleProperty, nameScope));
		xamlServiceProvider.Add(typeof(IReferenceProvider), service);
		Type typeFromHandle2 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver = new XmlNamespaceResolver();
		xmlNamespaceResolver.Add("", "http://xamarin.com/schemas/2014/forms");
		xmlNamespaceResolver.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xamlServiceProvider.Add(typeFromHandle2, new XamlTypeResolver(xmlNamespaceResolver, typeof(PageTemplate).GetTypeInfo().Assembly));
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(13, 29)));
		object style = ((IMarkupExtension)staticResourceExtension).ProvideValue((IServiceProvider)xamlServiceProvider);
		boxView.Style = (Style)style;
		grid.Children.Add(boxView);
		contentView.SetValue(Grid.RowProperty, 1);
		grid.Children.Add(contentView);
		pageTemplate.SetValue(ContentView.ContentProperty, grid);
	}

	private void __InitComponentRuntime()
	{
		this.LoadFromXaml(typeof(PageTemplate));
		BodyContent = this.FindByName<ContentView>("BodyContent");
	}
}
