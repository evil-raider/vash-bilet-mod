using System;
using System.CodeDom.Compiler;
using System.Reflection;
using Xamarin.Forms;
using Xamarin.Forms.Internals;
using Xamarin.Forms.Xaml;
using Xamarin.Forms.Xaml.Diagnostics;
using Xamarin.Forms.Xaml.Internals;

namespace TransportMobileClient.Views;

[XamlFilePath("Views\\PassDescriptionLabelSmall.xaml")]
public class PassDescriptionLabelSmall : Label
{
	public PassDescriptionLabelSmall()
	{
		InitializeComponent();
		FontSize = Device.GetNamedSize(NamedSize.Small, this) + 2.0;
	}

	[GeneratedCode("Xamarin.Forms.Build.Tasks.XamlG", "2.0.0.0")]
	private void InitializeComponent()
	{
		if (ResourceLoader.IsEnabled && ResourceLoader.CanProvideContentFor(new ResourceLoader.ResourceLoadingQuery
		{
			AssemblyName = typeof(PassDescriptionLabelSmall).GetTypeInfo().Assembly.GetName(),
			ResourcePath = "Views/PassDescriptionLabelSmall.xaml",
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
		PassDescriptionLabelSmall bindable;
		VisualDiagnostics.RegisterSourceInfo(bindable = this, new Uri("Views\\PassDescriptionLabelSmall.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 2, 2);
		NameScope value = (NameScope)(NameScope.GetNameScope(bindable) ?? new NameScope());
		NameScope.SetNameScope(bindable, value);
	}

	private void __InitComponentRuntime()
	{
		this.LoadFromXaml(typeof(PassDescriptionLabelSmall));
	}
}
