using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using NLog;
using Prism.Navigation;
using TransportMobileClient.Storage;
using TransportMobileClient.Utils;

namespace TransportMobileClient.ViewModels;

public class RouteManualSelectionVM : ViewModelBase, IInitialize
{
	private static readonly ILogger Log = Logs.Get<RouteManualSelectionVM>();

	private readonly SqliteRepository _rep;

	private readonly LoadRegionsInteractor _loadRegionsInteractor;

	private bool _isInfoVisible;

	private List<RegionVM> _regions;

	private RegionVM _selectedRegion;

	private string _info;

	private List<RouteRowVM> _routes;

	private RouteRowVM _selectedRoute;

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

	public List<RegionVM> Regions
	{
		get
		{
			return _regions;
		}
		private set
		{
			SetProperty(ref _regions, value, "Regions");
		}
	}

	public RegionVM SelectedRegion
	{
		get
		{
			return _selectedRegion;
		}
		set
		{
			SetProperty(ref _selectedRegion, value, OnSelectedRegionChanged, "SelectedRegion");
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

	public List<RouteRowVM> Routes
	{
		get
		{
			return _routes;
		}
		private set
		{
			SetProperty(ref _routes, value, "Routes");
		}
	}

	public RouteRowVM SelectedRoute
	{
		get
		{
			return _selectedRoute;
		}
		set
		{
			SetProperty(ref _selectedRoute, value, "SelectedRoute");
			if (_selectedRoute != null)
			{
				SelectedRoute = null;
				ShowVehicleNumberSelection(value);
			}
		}
	}

	public ICommand ChooseRegionCmd => new DelegateCommandAsync(ChooseRegion);

	public RouteManualSelectionVM(CommonServices commonServices, SqliteRepository rep, LoadRegionsInteractor loadRegionsInteractor)
		: base(commonServices)
	{
		_rep = rep;
		_loadRegionsInteractor = loadRegionsInteractor;
	}

	public async void Initialize(INavigationParameters ps)
	{
		await Update(async () =>
		{
			await LoadRegions();
			await LoadRoutes();
		});
	}

	private async Task Update(Func<Task> loadAction)
	{
		try
		{
			Info = "Загрузка маршрутов.\n\nПожалуйста, подождите...";
			IsInfoVisible = true;
			await loadAction();
			if (Routes.Count == 0)
			{
				Info = "Доступных маршрутов нет";
			}
			IsInfoVisible = Routes.Count == 0;
		}
		catch (Exception exception)
		{
			Log.Error(exception, "Ошибка загрузки списка маршрутов");
			Info = "Не удалось загрузить список маршрутов";
		}
	}

	private async Task LoadRegions()
	{
		(Regions, SelectedRegion) = await _loadRegionsInteractor.Run();
	}

	private async Task LoadRoutes()
	{
		List<RouteRowVM> routes = (from x in await _rep.Routes.GetRoutesForManualSelection(SelectedRegion?.Id ?? 0)
			group x by x.Name into x
			select new RouteRowVM(x.ToList())).ToList();
		Routes = routes;
	}

	private async void OnSelectedRegionChanged()
	{
		await Update(LoadRoutes);
	}

	private async void ShowVehicleNumberSelection(RouteRowVM route)
	{
		await Busy.Run(() => Navigation.ShowVehicleNumberSelection(route.SameNameRoutes), (Exception ex) =>
		{
			Log.Error(ex, "Не удалось открыть экран с выбором номера транспорта");
		});
	}

	private async Task ChooseRegion()
	{
		RegionVM regionVM = await Dialogs.ShowRegionSelection(Regions);
		if (regionVM != null)
		{
			SelectedRegion = regionVM;
		}
	}
}
