using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NLog;
using Prism.Navigation;
using TransportMobileClient.Storage;
using TransportMobileClient.Storage.Zones;
using TransportMobileClient.Utils;
using TransportMobileClient.ViewModels;

namespace TransportMobileClient.Features.StopSelection;

public class InStopSelectionVM : ViewModelBase, IInitialize, INavigatedAware
{
	private static readonly ILogger Log = Logs.Get<InStopSelectionVM>();

	private readonly SqliteRepository _rep;

	private bool _isInfoVisible;

	private string _info;

	private List<InStopRowVM> _stops;

	private InStopRowVM _selectedStop;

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

	public List<InStopRowVM> Stops
	{
		get
		{
			return _stops;
		}
		private set
		{
			SetProperty(ref _stops, value, "Stops");
		}
	}

	public InStopRowVM SelectedStop
	{
		get
		{
			return _selectedStop;
		}
		set
		{
			SetProperty(ref _selectedStop, value, "SelectedStop");
			if (!(_selectedStop == null))
			{
				SelectedStop = null;
				ShowOutStopSelection(new RouteStop(value.Number, value.Name));
			}
		}
	}

	public InStopSelectionVM(CommonServices commonServices, SqliteRepository rep)
		: base(commonServices)
	{
		_rep = rep;
	}

	public async void Initialize(INavigationParameters ps)
	{
		await Update(async () =>
		{
			await LoadStops();
		});
	}

	private async Task Update(Func<Task> loadAction)
	{
		try
		{
			Info = "Загрузка остановок.\n\nПожалуйста, подождите...";
			IsInfoVisible = true;
			await loadAction();
			if (Stops.Count == 0)
			{
				Info = "Доступных остановок нет";
			}
			IsInfoVisible = Stops.Count == 0;
		}
		catch (Exception exception)
		{
			Log.Error(exception, "Ошибка загрузки списка остановок");
			Info = "Не удалось загрузить список остановок";
		}
	}

	private async Task LoadStops()
	{
		Stops = (await _rep.Routes.GetInStops(State.MainVM.Route.GetIdentity())).Select((ZoneStop x) => new InStopRowVM(x.Number, x.Name)).ToList();
	}

	public void OnNavigatedFrom(INavigationParameters parameters)
	{
		if (!parameters.ContainsKey("InStopSelectionCanceled"))
		{
			Log.Debug("OnNavigatedFrom(): set InStopSelectionCanceled for route cancellation on main screen");
			parameters.Add("InStopSelectionCanceled", null);
		}
	}

	public void OnNavigatedTo(INavigationParameters parameters)
	{
	}

	private async void ShowOutStopSelection(RouteStop inStop)
	{
		await Busy.Run(() => Navigation.ShowOutStopSelection(inStop), (Exception ex) =>
		{
			Log.Error(ex, "Не удалось открыть экран с выбором остановки выхода");
		});
	}
}
