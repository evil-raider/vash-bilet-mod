using System.Threading;
using System.Threading.Tasks;
using SQLite;

namespace TransportMobileClient.Storage;

public class SqliteRepository
{
	private readonly SqliteStorage _storage;

	private SQLiteAsyncConnection Db => _storage.Db;

	public KeyValueRepository KeyValues { get; }

	public RouteRepository Routes { get; }

	public PassRepository Passes { get; }

	public ActivePassRepository ActivePasses { get; }

	public ActiveSbpSubscriptionRepository ActiveSbpSubscriptions { get; }

	public TicketRepository Tickets { get; }

	public ReplenishmentRepository Replenishments { get; }

	public CardIncrementRepository CardIncrements { get; }

	public SqliteRepository(SqliteStorage storage, IApp app)
	{
		_storage = storage;
		KeyValues = new KeyValueRepository(storage);
		Routes = new RouteRepository(storage, app.Version);
		Passes = new PassRepository(storage);
		ActivePasses = new ActivePassRepository(storage);
		ActiveSbpSubscriptions = new ActiveSbpSubscriptionRepository(storage);
		Tickets = new TicketRepository(storage);
		Replenishments = new ReplenishmentRepository(storage);
		CardIncrements = new CardIncrementRepository(storage);
	}

	public Task UpdateTariffs(Tariffs tariffs, CancellationToken cancel)
	{
		return Db.RunInTransactionAsync((SQLiteConnection c) =>
		{
			RouteRepository.UpdateAll(c, tariffs.Routes, cancel);
			PassRepository.UpdateAll(c, tariffs.Passes, tariffs.PassRouteLinks, cancel);
			KeyValueRepository.UpdateTariffsVersion(c, tariffs.Version, cancel);
		});
	}
}
