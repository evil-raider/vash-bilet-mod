using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using NLog;
using Prism.Navigation;
using TransportMobileClient.Events;
using TransportMobileClient.Storage;
using TransportMobileClient.Utils;

namespace TransportMobileClient.ViewModels;

public class ActivePassSelectionVM : ViewModelBase, IInitialize, IDestructible
{
	private static readonly ILogger Log = Logs.Get<ActivePassSelectionVM>();

	private readonly ILoadActivePassesInteractor _loadActivePassesInteractor;

	private readonly SubscriptionList _subscriptions;

	private bool _isInfoVisible;

	private string _info;

	private List<ActivePassRow> _activePasses = new List<ActivePassRow>();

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

	public List<ActivePassRow> ActivePasses
	{
		get
		{
			return _activePasses;
		}
		private set
		{
			SetProperty(ref _activePasses, value, "ActivePasses");
		}
	}

	public ICommand UsePassCmd => new DelegateCommandAsync<ActivePassRow>(UsePass);

	public ActivePassSelectionVM(CommonServices commonServices, ILoadActivePassesInteractor loadActivePassesInteractor)
		: base(commonServices)
	{
		_loadActivePassesInteractor = loadActivePassesInteractor;
		_subscriptions = SubscriptionList.New(Events.SubscribeUI<TicketConfirmedEvent>(OnTicketConfirmed), Events.SubscribeUI<ActivePassesUpdated>(OnActivePassesUpdated));
	}

	public void Destroy()
	{
		_subscriptions.RemoveAll();
	}

	public async void Initialize(INavigationParameters ps)
	{
		try
		{
			Info = "Загрузка действующих проездных.\n\nПожалуйста, подождите...";
			IsInfoVisible = true;
			await Update();
		}
		catch (Exception exception)
		{
			Log.Error(exception, "Ошибка загрузки действующих проездных");
			Info = "Ошибка загрузки действующих проездных";
		}
	}

	private async void OnActivePassesUpdated(ActivePassesUpdated ev)
	{
		try
		{
			await Update();
		}
		catch (Exception exception)
		{
			Log.Error(exception, "Ошибка обработки события обновления действующих проездных");
		}
	}

	private async void OnTicketConfirmed(TicketConfirmedEvent ev)
	{
		try
		{
			await Update();
			Events.Publish<ForceActivePassesUpdate>();
		}
		catch (Exception exception)
		{
			Log.Error(exception, $"Ошибка обработки события подтверждения билета: {ev.TicketId}");
		}
	}

	private async Task Update()
	{
		Route route = State.MainVM.Route;
		int routeId = route.ParentRouteId ?? route.RouteId;
		List<ActivePassRow> list = await _loadActivePassesInteractor.Run(routeId);
		if (!list.SequenceEqual(ActivePasses))
		{
			ActivePasses = list;
		}
		if (ActivePasses.Count == 0)
		{
			Info = "Нет действующих проездных";
		}
		IsInfoVisible = ActivePasses.Count == 0;
	}

	private Task UsePass(ActivePassRow selectedRow)
	{
		return Navigation.GoBackAsync(new NavigationParameters { { "SelectedActivePass", selectedRow.Source } });
	}
}
