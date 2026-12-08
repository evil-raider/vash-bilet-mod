using Server.Client.Models.Data;
using TransportMobileClient.Events;
using TransportMobileClient.Services.Workers.Tariffs;
using TransportMobileClient.Storage;
using TransportMobileClient.Utils;

namespace TransportMobileClient.Services;

internal class HttpAdministrationService
{
	private readonly IEvents _events;

	private readonly SqliteRepository _rep;

	private SimpleHttpServer _httpServer;

	public HttpAdministrationService(IEvents events, SqliteRepository rep)
	{
		_events = events;
		_rep = rep;
	}

	public void Start(string dataDir, string logsDir)
	{
		_httpServer = new SimpleHttpServer(dataDir, logsDir, 1984);
		_httpServer.TicketConfirmed += OnTicketConfirmed;
		_httpServer.DemoTicketsRequired += OnDemoTicketsRequired;
		_httpServer.RemoveAllTicketsRequired += OnRemoveAllTicketsRequired;
		_httpServer.DemoTariffsRequired += OnDemoTariffsRequired;
	}

	public void StopSafe()
	{
		_httpServer?.StopSafe();
	}

	private async void OnTicketConfirmed(SimpleHttpServer.TicketConfirmedEventArgs args)
	{
		Ticket t = await _rep.Tickets.ByOrderNumber(args.OrderNumber);
		if (!(t == null))
		{
			t.ServerId = args.ServierId;
			await _rep.Tickets.Update(t);
			_events.Publish(new TicketConfirmedEvent(t.Id));
		}
	}

	private async void OnDemoTicketsRequired(string phoneNumber)
	{
		await _rep.Tickets.CreateDemoTickets(phoneNumber);
	}

	private async void OnRemoveAllTicketsRequired()
	{
		await _rep.Tickets.DeleteAll();
	}

	private async void OnDemoTariffsRequired(TransportData demoTariffs)
	{
		int version = await _rep.KeyValues.GetTariffsVersion();
		await _rep.UpdateTariffs(new Tariffs(version, TariffsServerWorkerMapper.MapToStorageRoutes(demoTariffs.Trips, null, null), TariffsServerWorkerMapper.MapToStoragePasses(demoTariffs.LongTicketTypes, null, null), TariffsServerWorkerMapper.MapToStoragePassRouteLinks(demoTariffs.LongTicketBindings, null, null)), default);
	}
}
