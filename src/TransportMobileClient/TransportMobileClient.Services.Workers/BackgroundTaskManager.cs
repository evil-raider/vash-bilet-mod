using System.Threading.Tasks;
using NLog;
using Server.Client;
using TransportMobileClient.Events;
using TransportMobileClient.Services.DeviceMetrics;
using TransportMobileClient.Services.Workers.ActivePasses;
using TransportMobileClient.Services.Workers.ActiveSbpSubscriptions;
using TransportMobileClient.Services.Workers.CardIncrements;
using TransportMobileClient.Services.Workers.Tariffs;
using TransportMobileClient.Services.Workers.TicketSender;
using TransportMobileClient.Storage;
using TransportMobileClient.Utils;

namespace TransportMobileClient.Services.Workers;

public class BackgroundTaskManager : IBackgroundServerWorker
{
	public enum TaskManagerState
	{
		None,
		Paused,
		Running
	}

	private static readonly ILogger Log = Logs.Get<BackgroundTaskManager>();

	private readonly IServerClient _server;

	private readonly INotificationManager _notificationManager;

	private readonly IUserDataStorage _userData;

	private readonly SqliteRepository _rep;

	private readonly IDeviceMetricsProvider _deviceMetricsProvider;

	private readonly IEvents _events;

	private TariffsServerWorker _tariffs;

	private BalanceUpdaterServerWorker _balance;

	private TicketsSenderServerWorker _tickets;

	private ActivePassesServerWorker _activePasses;

	private CardIncrementsServerWorker _cardIncrements;

	private ActiveSbpSubscriptionsWorker _activeSbpSubscriptions;

	private TaskManagerState _state;

	public BackgroundTaskManager(IServerClient server, INotificationManager notificationManager, IUserDataStorage userData, SqliteRepository rep, IDeviceMetricsProvider deviceMetricsProvider, IEvents events)
	{
		_server = server;
		_notificationManager = notificationManager;
		_userData = userData;
		_rep = rep;
		_deviceMetricsProvider = deviceMetricsProvider;
		_events = events;
		_state = TaskManagerState.None;
	}

	public void Start()
	{
		if (_state != TaskManagerState.Running)
		{
			Log.Debug("Starting background services");
			Tasking tasking = new Tasking();
			_tariffs = new TariffsServerWorker(tasking, new TariffsServerWorkerIteration(_server, _userData, _rep, _deviceMetricsProvider, tasking));
			_balance = new BalanceUpdaterServerWorker(_rep, _server, _userData, _events, _notificationManager, tasking);
			_tickets = NewTicketSenderWorker(tasking);
			_activePasses = NewActivePassesWorker(tasking);
			_cardIncrements = NewCardIncrementsWorker(tasking);
			_activeSbpSubscriptions = NewActiveSbpSubscriptionsWorker(tasking);
			_tariffs.Start();
			_balance.Start();
			_tickets.Start();
			_activePasses.Start();
			_cardIncrements.Start();
			_activeSbpSubscriptions.Start();
			_state = TaskManagerState.Running;
		}
	}

	private TicketsSenderServerWorker NewTicketSenderWorker(Tasking tasking)
	{
		return new TicketsSenderServerWorker(_events, tasking, new TicketsSenderServerWorkerIteration(_events, _server, _rep, tasking, new DirectPaymentTicketSender(_rep, _events, _server)));
	}

	private ActivePassesServerWorker NewActivePassesWorker(Tasking tasking)
	{
		return new ActivePassesServerWorker(_events, tasking, new ActivePassesWorkerIteration(_events, _server, _rep, tasking, _userData, new ActivePassesWorkerCache(_rep)));
	}

	private CardIncrementsServerWorker NewCardIncrementsWorker(Tasking tasking)
	{
		return new CardIncrementsServerWorker(_events, tasking, new CardIncrementsWorkerIteration(_events, _server, _rep, tasking, _userData));
	}

	private ActiveSbpSubscriptionsWorker NewActiveSbpSubscriptionsWorker(Tasking tasking)
	{
		return new ActiveSbpSubscriptionsWorker(_events, tasking, new ActiveSbpSubscriptionsWorkerIteration(_events, _server, _rep, tasking, _userData));
	}

	public async Task Pause()
	{
		if (_state == TaskManagerState.Running)
		{
			Log.Debug("Pause(): stopping background services");
			await Stop();
			_state = TaskManagerState.Paused;
		}
	}

	public void Resume()
	{
		if (_state == TaskManagerState.Paused)
		{
			Log.Debug("Resume(): starting background services");
			Start();
		}
	}

	public async Task Stop()
	{
		Log.Debug("Stopping background services");
		if (_tariffs != null)
		{
			await Task.WhenAll(_tariffs.Stop(), _balance.Stop(), _tickets.Stop(), _activePasses.Stop(), _cardIncrements.Stop(), _activeSbpSubscriptions.Stop());
		}
		Log.Debug("All background services stopped!");
		_tariffs = null;
		_balance = null;
		_tickets = null;
		_activePasses = null;
		_cardIncrements = null;
		_activeSbpSubscriptions = null;
		_state = TaskManagerState.None;
	}
}
