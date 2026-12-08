using System;
using System.Collections.Generic;
using System.Linq;
using NLog;
using Prism.Navigation;
using TransportMobileClient.Services.QRCode;
using TransportMobileClient.Storage;
using TransportMobileClient.Utils;

namespace TransportMobileClient.ViewModels;

public class VehicleManualSelectionVM : ViewModelBase, IInitialize
{
	private static readonly ILogger Log = Logs.Get<RouteManualSelectionVM>();

	private readonly SaveSelectedRouteRegionIdIfNew _saveSelectedRouteRegionIdIfNew;

	private readonly GetVehicleNumbersInteractor _getVehicleNumbersInteractor;

	private List<VehicleRowVM> _vehiclesWithoutFilter;

	private bool _isInfoVisible;

	private string _info;

	private List<VehicleRowVM> _vehicles = new List<VehicleRowVM>();

	private VehicleRowVM _selectedVehicle;

	private string _filter = string.Empty;

	public bool IsInfoVisible
	{
		get
		{
			return _isInfoVisible;
		}
		private set
		{
			SetProperty(ref _isInfoVisible, value, "IsInfoVisible");
		}
	}

	public string Info
	{
		get
		{
			return _info;
		}
		private set
		{
			SetProperty(ref _info, value, "Info");
		}
	}

	public List<VehicleRowVM> Vehicles
	{
		get
		{
			return _vehicles;
		}
		private set
		{
			SetProperty(ref _vehicles, value, "Vehicles");
		}
	}

	public VehicleRowVM SelectedVehicle
	{
		get
		{
			return _selectedVehicle;
		}
		set
		{
			SetProperty(ref _selectedVehicle, value, "SelectedVehicle");
			if (_selectedVehicle != null)
			{
				ShowMainWithSelectedRoute();
			}
		}
	}

	public string Filter
	{
		get
		{
			return _filter;
		}
		set
		{
			SetProperty(ref _filter, value, OnFilterChanged, "Filter");
		}
	}

	public VehicleManualSelectionVM(CommonServices commonServices, SaveSelectedRouteRegionIdIfNew saveSelectedRouteRegionIdIfNew, GetVehicleNumbersInteractor getVehicleNumbersInteractor)
		: base(commonServices)
	{
		_saveSelectedRouteRegionIdIfNew = saveSelectedRouteRegionIdIfNew;
		_getVehicleNumbersInteractor = getVehicleNumbersInteractor;
	}

	public async void Initialize(INavigationParameters ps)
	{
		try
		{
			List<Route> value = ps.GetValue<List<Route>>("Route");
			Info = "Загрузка номеров транспортных средств.\n\nПожалуйста, подождите...";
			IsInfoVisible = true;
			_vehiclesWithoutFilter = await _getVehicleNumbersInteractor.ForSameNameRoutes(value);
			Vehicles = _vehiclesWithoutFilter;
			if (Vehicles.Count == 0)
			{
				Info = "Доступных номеров транспортных средств нет";
			}
			IsInfoVisible = Vehicles.Count == 0;
		}
		catch (Exception exception)
		{
			Log.Error(exception, "Ошибка загрузки номеров ТС");
			Info = "Не удалось загрузить список номеров транспортных средств";
		}
	}

	private void OnFilterChanged()
	{
		if (_vehiclesWithoutFilter != null)
		{
			Vehicles = (Filter.IsNullOrEmpty() ? _vehiclesWithoutFilter : _vehiclesWithoutFilter.Where((VehicleRowVM x) => x.Number.IndexOf(Filter, StringComparison.InvariantCultureIgnoreCase) >= 0).ToList());
		}
	}

	private async void ShowMainWithSelectedRoute()
	{
		await Busy.Run(async () =>
		{
			Route route = SelectedVehicle.Route;
			await _saveSelectedRouteRegionIdIfNew.Run(route.RegionId);
			RouteQr routeQr = NewRouteQr(route, SelectedVehicle.Number);
			RouteState routeState = new RouteState(route, routeQr, null);
			await Navigation.ShowMainWithSelectedRoute(routeState);
		}, (Exception ex) =>
		{
			Log.Error(ex, "Не удалось открыть главный экран");
		});
	}

	private static RouteQr NewRouteQr(Route r, string vehicleId)
	{
		return new RouteQr(r.CarrierId, r.RouteId, vehicleId);
	}
}
