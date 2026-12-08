using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NLog;
using Prism.Navigation;
using TransportMobileClient.Storage;
using TransportMobileClient.Utils;

namespace TransportMobileClient.ViewModels;

public class SubRouteManualSelectionVM : ViewModelBase, IInitialize, INavigatedAware
{
	private static readonly ILogger Log = Logs.Get<SubRouteManualSelectionVM>();

	private readonly SqliteRepository _rep;

	private SubRouteManualSelectionType _selectionType;

	private ActivePass _selectedPass;

	private bool _isInfoVisible;

	private string _info;

	private List<SubRouteRowVM> _subRoutes;

	private SubRouteRowVM _selectedSubRoute;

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

	public List<SubRouteRowVM> SubRoutes
	{
		get
		{
			return _subRoutes;
		}
		private set
		{
			SetProperty(ref _subRoutes, value, "SubRoutes");
		}
	}

	public SubRouteRowVM SelectedSubRoute
	{
		get
		{
			return _selectedSubRoute;
		}
		set
		{
			SetProperty(ref _selectedSubRoute, value, "SelectedSubRoute");
			ShowMainScreen(value);
		}
	}

	public SubRouteManualSelectionVM(CommonServices commonServices, SqliteRepository rep)
		: base(commonServices)
	{
		_rep = rep;
	}

	public async void Initialize(INavigationParameters ps)
	{
		_selectionType = ps.GetValue<SubRouteManualSelectionType>("SelectionType");
		_selectedPass = ps.GetValue<ActivePass>("SelectedPass");
		await Update(async () =>
		{
			await LoadSubRoutes();
		});
	}

	private async Task Update(Func<Task> loadAction)
	{
		try
		{
			Info = "Загрузка подмаршрутов.\n\nПожалуйста, подождите...";
			IsInfoVisible = true;
			await loadAction();
			if (SubRoutes.Count == 0)
			{
				Info = "Доступных подмаршрутов нет";
			}
			IsInfoVisible = SubRoutes.Count == 0;
		}
		catch (Exception exception)
		{
			Log.Error(exception, "Ошибка загрузки списка подмаршрутов");
			Info = "Не удалось загрузить список подмаршрутов";
		}
	}

	private async Task LoadSubRoutes()
	{
		IEnumerable<Route> enumerable = await _rep.Routes.GetSubRoutesForManualSelection(State.MainVM.Route.GetIdentity());
		LogFoundSubRoutes(enumerable);
		SubRoutes = enumerable.Select((Route x) => new SubRouteRowVM(x)).ToList();
	}

	private static void LogFoundSubRoutes(IEnumerable<Route> subRoutes)
	{
		StringBuilder stringBuilder = new StringBuilder("Найдены подмаршруты для показа:\n");
		stringBuilder.AppendJoin('\n', subRoutes);
		Log.Debug(stringBuilder.ToString);
	}

	public void OnNavigatedFrom(INavigationParameters parameters)
	{
		if (!parameters.ContainsKey("SelectedSubRoute"))
		{
			Log.Debug("OnNavigatedFrom(): set SelectedSubRoute to null for route cancellation on main screen");
			parameters.Add("SelectedSubRoute", null);
		}
	}

	public void OnNavigatedTo(INavigationParameters parameters)
	{
	}

	private async void ShowMainScreen(SubRouteRowVM selectedSubRoute)
	{
		await Busy.Run(() => Navigation.ShowMainWithSelectedSubRoute(_selectionType, _selectedPass, selectedSubRoute.Source), (Exception ex) =>
		{
			Log.Error(ex, "Не удалось показать главный экран с выбранным подмаршрутом");
		});
	}
}
