using System;
using System.Threading.Tasks;
using NLog;
using Prism.Navigation;
using TransportMobileClient.Storage;
using TransportMobileClient.Utils;

namespace TransportMobileClient.ViewModels.Main;

public class MainVMOnNavigatedTo
{
	private static readonly ILogger Log = Logs.Get<MainVMOnNavigatedTo>();

	private readonly MainRouteVM _routeVM;

	private readonly Func<Task> _updateAll;

	private readonly Func<INavigationParameters, Task<bool>>[] _handlers;

	public MainVMOnNavigatedTo(MainRouteVM routeVm, Func<Task> updateAll)
	{
		_routeVM = routeVm;
		_updateAll = updateAll;
		_handlers = new Func<INavigationParameters, Task<bool>>[6] { AfterActivePassSelection, AfterSubRouteSelection, AfterPayTypeSelection, AfterZoneSelection, AfterVrnSelection, AfterOther };
	}

	public async Task Invoke(INavigationParameters parameters)
	{
		try
		{
			Func<INavigationParameters, Task<bool>>[] handlers = _handlers;
			for (int i = 0; i < handlers.Length && !(await handlers[i](parameters)); i++)
			{
			}
		}
		catch (Exception exception)
		{
			Log.Error(exception, "Ошибка обработки события OnNavigatedTo");
		}
	}

	private async Task<bool> AfterActivePassSelection(INavigationParameters parameters)
	{
		if (!parameters.TryGetValue<ActivePass>("SelectedActivePass", out var value))
		{
			return false;
		}
		Log.Debug($"After active pass selection: selectedActivePass={value}");
		await _routeVM.SelectSubRouteIfNeededOrPay(value);
		return true;
	}

	private async Task<bool> AfterSubRouteSelection(INavigationParameters parameters)
	{
		if (!parameters.TryGetValue<Route>("SelectedSubRoute", out var value))
		{
			return false;
		}
		if (value == null)
		{
			Log.Debug("After sub route selection canceled");
			await _routeVM.Cancel();
		}
		else
		{
			SubRouteManualSelectionType value2 = parameters.GetValue<SubRouteManualSelectionType>("SelectionType");
			ActivePass value3 = parameters.GetValue<ActivePass>("SelectedPass");
			Log.Debug($"After sub route selection: selectionType={value2} subRoute={value} selectedPass={value3}");
			await _routeVM.OnSubRouteSelected(value2, value3, value);
		}
		return true;
	}

	private async Task<bool> AfterPayTypeSelection(INavigationParameters parameters)
	{
		if (!parameters.TryGetValue<ActivePass>("PayTypeSelectionPageParams.SelectedActivePass", out var value))
		{
			return false;
		}
		Log.Debug($"After pay type selection: selectedActivePass={value}");
		if (!(value == null))
		{
			await _routeVM.SelectSubRouteIfNeededOrPay(value);
		}
		else
		{
			await _routeVM.Pay(null);
		}
		return true;
	}

	private async Task<bool> AfterZoneSelection(INavigationParameters parameters)
	{
		if (parameters.ContainsKey("InStopSelectionCanceled"))
		{
			Log.Debug("After in stop selection canceled");
			await _routeVM.Cancel();
			return true;
		}
		if (parameters.TryGetValue<RouteZone>("OutStopSelectionPageParams.Result", out var value))
		{
			Log.Debug($"After in and out stop selection: {value}");
			await _routeVM.OnZoneSelected(value);
			return true;
		}
		return false;
	}

	private async Task<bool> AfterVrnSelection(INavigationParameters parameters)
	{
		if (!parameters.TryGetValue<RouteState>("RouteState", out var value))
		{
			return false;
		}
		Log.Debug("After vrn selection");
		await _routeVM.SetRouteState(value);
		return true;
	}

	private async Task<bool> AfterOther(INavigationParameters parameters)
	{
		Log.Debug("After other: updating all MainVM");
		await _updateAll();
		return true;
	}
}
