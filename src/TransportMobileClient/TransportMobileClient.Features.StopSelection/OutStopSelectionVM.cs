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

public class OutStopSelectionVM : ViewModelBase, IInitialize
{
	private static readonly ILogger Log = Logs.Get<OutStopSelectionVM>();

	private readonly SqliteRepository _rep;

	private RouteStop _inStop;

	private bool _isInfoVisible;

	private string _info;

	private List<OutStopRowVM> _stops;

	private OutStopRowVM _selectedStop;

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

	public List<OutStopRowVM> Stops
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

	public OutStopRowVM SelectedStop
	{
		get
		{
			return _selectedStop;
		}
		set
		{
			SetProperty(ref _selectedStop, value, "SelectedStop");
			if (!(_selectedStop == null) && !value.InStop)
			{
				SelectedStop = null;
				ShowMain(value);
			}
		}
	}

	public OutStopSelectionVM(CommonServices commonServices, SqliteRepository rep)
		: base(commonServices)
	{
		_rep = rep;
	}

	public async void Initialize(INavigationParameters ps)
	{
		await Update(async () =>
		{
			_inStop = ps.GetValue<RouteStop>("InStop");
			await LoadStops(_inStop.Number);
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

	private async Task LoadStops(int inStopNumber)
	{
		Stops = (await _rep.Routes.GetOutStops(State.MainVM.Route.GetIdentity(), inStopNumber)).Select((ZoneOutStop x) => new OutStopRowVM(x.Info.Number, x.Info.Name, x.Price, x.Info.Number == inStopNumber, x.IsForwardDirection)).ToList();
	}

	private async void ShowMain(OutStopRowVM outStop)
	{
		await Busy.Run(() => Navigation.ShowMainWithSelectedStops(new RouteZone(_inStop, new RouteStop(outStop.Number, outStop.Name), outStop.Price, outStop.IsForwardDirection)), (Exception ex) =>
		{
			Log.Error(ex, "Не удалось открыть экран с выбором остановки выхода");
		});
	}
}
