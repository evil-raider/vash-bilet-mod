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

public class PayTypeSelectionVM : ViewModelBase, IInitialize, IDestructible
{
	private static readonly ILogger Log = Logs.Get<PayTypeSelectionVM>();

	private readonly ILoadActivePassesInteractor _loadActivePassesInteractor;

	private readonly SubscriptionList _subscriptions;

	private bool _canBuyTicket = true;

	private bool _isInfoVisible;

	private string _info;

	private List<PayTypeRow> _payTypes = new List<PayTypeRow>();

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

	public List<PayTypeRow> PayTypes
	{
		get
		{
			return _payTypes;
		}
		private set
		{
			SetProperty(ref _payTypes, value, "PayTypes");
		}
	}

	public ICommand UsePassCmd => new DelegateCommandAsync<ActivePassRow>(UsePass);

	public ICommand PayCmd => new DelegateCommandAsync(Pay);

	public PayTypeSelectionVM(CommonServices commonServices, ILoadActivePassesInteractor loadActivePassesInteractor)
		: base(commonServices)
	{
		_loadActivePassesInteractor = loadActivePassesInteractor;
		_subscriptions = SubscriptionList.New(Events.SubscribeUI<TicketConfirmedEvent>(OnTicketConfirmed), Events.SubscribeUI<ActivePassesUpdated>(OnActivePassesUpdated), Events.SubscribeUI<BalanceUpdatedEvent>(OnBalanceUpdated));
	}

	public void Destroy()
	{
		_subscriptions.RemoveAll();
	}

	public async void Initialize(INavigationParameters ps)
	{
		try
		{
			_canBuyTicket = ps.GetValue<bool>("CanBuyTicket");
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

	private void OnBalanceUpdated(BalanceUpdatedEvent ev)
	{
		try
		{
			Log.Debug("OnBalanceUpdated()");
			if (PayTypes.Count != 0)
			{
				List<PayTypeRow> payTypes = PayTypes;
				PayTypeRow payTypeRow = payTypes[payTypes.Count - 1];
				PayRow pay = payTypeRow.Pay;
				_canBuyTicket = ev.Value >= pay.Price;
				bool flag = IsPayBuySbpVisible();
				if (flag != pay.IsPayBySbpVisible)
				{
					List<PayTypeRow> payTypes2 = PayTypes;
					payTypes2[payTypes2.Count - 1] = payTypeRow with
					{
						Pay = pay with
						{
							IsPayBySbpVisible = flag
						}
					};
					Log.Debug($"IsPayBySbpVisible updated: {flag}");
				}
			}
		}
		catch (Exception exception)
		{
			Log.Error(exception, "Ошибка обработки события обновления баланса");
		}
	}

	private async Task Update()
	{
		Route route = State.MainVM.Route;
		int routeId = route.ParentRouteId ?? route.RouteId;
		List<PayTypeRow> list = (await _loadActivePassesInteractor.Run(routeId)).Select((ActivePassRow x) => new PayTypeRow(x, null)).ToList();
		list.Add(new PayTypeRow(null, new PayRow(State.MainVM.Route.Price, IsPayBuySbpVisible())));
		if (!list.SequenceEqual(PayTypes))
		{
			PayTypes = list;
		}
		IsInfoVisible = false;
	}

	private bool IsPayBuySbpVisible()
	{
		if (_canBuyTicket)
		{
			return State.MainVM.Route.PayBySbp;
		}
		return true;
	}

	private Task UsePass(ActivePassRow selectedRow)
	{
		return Navigation.GoBackAsync(new NavigationParameters { { "PayTypeSelectionPageParams.SelectedActivePass", selectedRow.Source } });
	}

	private Task Pay()
	{
		return Navigation.GoBackAsync(new NavigationParameters { { "PayTypeSelectionPageParams.SelectedActivePass", null } });
	}
}
