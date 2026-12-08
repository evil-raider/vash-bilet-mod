using System.Threading.Tasks;
using Prism.Mvvm;
using Prism.Navigation;
using TransportMobileClient.Events;
using TransportMobileClient.Utils;

namespace TransportMobileClient.ViewModels;

public abstract class ViewModelBase : BindableBase
{
	private readonly CommonServices _commonServices;

	protected INavigationService Navigation => _commonServices.Navigation;

	protected IAppDialogService Dialogs => _commonServices.Dialogs;

	protected IEvents Events => _commonServices.Events;

	protected IDeviceTime DeviceTime => _commonServices.DeviceTime;

	protected ViewModelState State => _commonServices.ViewModelState;

	public BusyVM Busy { get; protected set; } = new BusyVM();

	protected bool IsBusy
	{
		get
		{
			return Busy.Yes;
		}
		set
		{
			Busy.Yes = value;
		}
	}

	protected ViewModelBase(CommonServices commonServices)
	{
		_commonServices = commonServices;
	}

	protected Task ShowBusy(string text)
	{
		return Busy.Show(text);
	}

	protected Task HideBusy()
	{
		return Busy.Hide();
	}
}
