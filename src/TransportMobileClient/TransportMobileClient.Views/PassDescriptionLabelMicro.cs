using System;
using System.CodeDom.Compiler;
using System.Reflection;
using Xamarin.Forms;
using Xamarin.Forms.Internals;
using Xamarin.Forms.Xaml;
using Xamarin.Forms.Xaml.Diagnostics;
using Xamarin.Forms.Xaml.Internals;

namespace TransportMobileClient.Views;

[XamlFilePath("Views\\PassDescriptionLabelMicro.xaml")]
public class PassDescriptionLabelMicro : Label
{
	public PassDescriptionLabelMicro()
	{
		InitializeComponent();
		bool flag = Device.RuntimePlatform == "Android";
		FontSize = Device.GetNamedSize(NamedSize.Micro, this) + (double)((!flag) ? 1 : 3);
	}

	[GeneratedCode("Xamarin.Forms.Build.Tasks.XamlG", "2.0.0.0")]
	private void InitializeComponent()
	{
		if (ResourceLoader.IsEnabled && ResourceLoader.CanProvideContentFor(new ResourceLoader.ResourceLoadingQuery
		{
			AssemblyName = typeof(PassDescriptionLabelMicro).GetTypeInfo().Assembly.GetName(),
			ResourcePath = "Views/PassDescriptionLabelMicro.xaml",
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
		PassDescriptionLabelMicro bindable;
		VisualDiagnostics.RegisterSourceInfo(bindable = this, new Uri("Views\\PassDescriptionLabelMicro.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 2, 2);
		NameScope value = (NameScope)(NameScope.GetNameScope(bindable) ?? new NameScope());
		NameScope.SetNameScope(bindable, value);
	}

	private void __InitComponentRuntime()
	{
		this.LoadFromXaml(typeof(PassDescriptionLabelMicro));
	}
}
