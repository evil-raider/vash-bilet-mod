using Prism.Navigation;
using TransportMobileClient.Events;
using TransportMobileClient.Utils;

namespace TransportMobileClient.ViewModels;

public class CommonServices
{
	public INavigationService Navigation { get; }

	public IEvents Events { get; }

	public IDeviceTime DeviceTime { get; }

	public ViewModelState ViewModelState { get; }

	public IAppDialogService Dialogs { get; }

	public CommonServices(INavigationService navigation, IAppDialogService dialogs, IEvents events, IDeviceTime deviceTime, ViewModelState viewModelState)
	{
		Navigation = navigation;
		Dialogs = dialogs;
		Events = events;
		DeviceTime = deviceTime;
		ViewModelState = viewModelState;
	}
}
