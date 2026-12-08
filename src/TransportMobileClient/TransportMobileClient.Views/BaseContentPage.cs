using System;
using System.CodeDom.Compiler;
using System.Reflection;
using Xamarin.Forms;
using Xamarin.Forms.Internals;
using Xamarin.Forms.Xaml;
using Xamarin.Forms.Xaml.Diagnostics;
using Xamarin.Forms.Xaml.Internals;

namespace TransportMobileClient.Views;

[XamlFilePath("Views\\BaseContentPage.xaml")]
public class BaseContentPage : ContentPage
{
	private object _oldBindingContext;

	private bool _suspendOnBindingContextChanged;

	public BaseContentPage()
	{
		InitializeComponent();
	}

	protected override void OnBindingContextChanged()
	{
		FixFlickeringOnNullBinding();
		base.OnBindingContextChanged();
	}

	private void FixFlickeringOnNullBinding()
	{
		if (_suspendOnBindingContextChanged)
		{
			return;
		}
		_suspendOnBindingContextChanged = true;
		try
		{
			object bindingContext = BindingContext;
			if (bindingContext == null && _oldBindingContext != null)
			{
				BindingContext = _oldBindingContext;
			}
			else
			{
				_oldBindingContext = bindingContext;
			}
		}
		finally
		{
			_suspendOnBindingContextChanged = false;
		}
	}

	[GeneratedCode("Xamarin.Forms.Build.Tasks.XamlG", "2.0.0.0")]
	private void InitializeComponent()
	{
		if (ResourceLoader.IsEnabled && ResourceLoader.CanProvideContentFor(new ResourceLoader.ResourceLoadingQuery
		{
			AssemblyName = typeof(BaseContentPage).GetTypeInfo().Assembly.GetName(),
			ResourcePath = "Views/BaseContentPage.xaml",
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
		TitleView value;
		VisualDiagnostics.RegisterSourceInfo(value = new TitleView(), new Uri("Views\\BaseContentPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 9, 6);
		BaseContentPage baseContentPage;
		VisualDiagnostics.RegisterSourceInfo(baseContentPage = this, new Uri("Views\\BaseContentPage.xaml" + ";assembly=" + "TransportMobileClient", UriKind.RelativeOrAbsolute), 2, 2);
		NameScope value2 = (NameScope)(NameScope.GetNameScope(baseContentPage) ?? new NameScope());
		NameScope.SetNameScope(baseContentPage, value2);
		baseContentPage.SetValue(VisualElement.BackgroundColorProperty, Color.White);
		baseContentPage.SetValue(Page.TitleProperty, "Ваш Билет");
		baseContentPage.SetValue(NavigationPage.TitleViewProperty, value);
	}

	private void __InitComponentRuntime()
	{
		this.LoadFromXaml(typeof(BaseContentPage));
	}
}
