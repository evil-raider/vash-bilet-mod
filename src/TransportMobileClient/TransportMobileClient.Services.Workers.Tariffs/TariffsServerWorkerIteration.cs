using System;
using System.Runtime.ExceptionServices;
using System.Threading;
using System.Threading.Tasks;
using NLog;
using Server.Client;
using Server.Client.Models;
using Server.Client.Models.Data;
using Server.Client.Utils;
using TransportMobileClient.Services.DeviceMetrics;
using TransportMobileClient.Storage;
using TransportMobileClient.Utils;

namespace TransportMobileClient.Services.Workers.Tariffs;

public class TariffsServerWorkerIteration : ITariffsServerWorkerIteration
{
	private static readonly ILogger Log = Logs.Get<TariffsServerWorkerIteration>();

	public static readonly TimeSpan IntervalBetweenIterations = TimeSpan.FromSeconds(300.0);

	private readonly IServerClient _server;

	private readonly IUserDataStorage _userData;

	private readonly SqliteRepository _rep;

	private readonly IDeviceMetricsProvider _deviceMetricsProvider;

	private readonly ITasking _tasking;

	private bool _isLoggedIn;

	public TariffsServerWorkerIteration(IServerClient server, IUserDataStorage userData, SqliteRepository rep, IDeviceMetricsProvider deviceMetricsProvider, ITasking tasking)
	{
		_server = server;
		_userData = userData;
		_rep = rep;
		_deviceMetricsProvider = deviceMetricsProvider;
		_tasking = tasking;
	}

	public async Task Execute(CancellationToken cancel)
	{
		Exception obj = null;
		try
		{
			_ = 3;
			try
			{
				string phoneNumber = await _userData.GetVerifiedPhoneNumber();
				int currentTariffsVersion = await _rep.KeyValues.GetTariffsVersion();
				if (await LoginIfNeeded(phoneNumber, currentTariffsVersion, cancel))
				{
					await LoadTariffsIfNeeded(phoneNumber, currentTariffsVersion, cancel);
				}
			}
			catch (OperationCanceledException)
			{
				if (cancel.IsCancellationRequested)
				{
					throw;
				}
				Log.Error("Ошибка проверки версии тарифов: нет связи с сервером");
			}
			catch (Exception exception)
			{
				Log.Error(exception, "Ошибка проверки версии тарифов");
			}
		}
		catch (Exception obj2)
		{
			obj = obj2;
		}
		await _tasking.Delay(IntervalBetweenIterations, cancel);
		Exception obj3 = obj;
		if (obj3 != null)
		{
			ExceptionDispatchInfo.Capture(obj3).Throw();
		}
	}

	private async Task<bool> LoginIfNeeded(string phoneNumber, int currentTariffsVersion, CancellationToken cancel)
	{
		if (!_isLoggedIn && currentTariffsVersion == (await Login(phoneNumber, currentTariffsVersion, cancel)).ServerTariffsFileVersion)
		{
			return false;
		}
		return true;
	}

	private async Task<ServerResponse> Login(string phoneNumber, int currentTariffsVersion, CancellationToken cancel)
	{
		string deviceId = await _userData.GetDeviceId();
		LoginRequest request = TariffsServerWorkerMapper.NewLoginRequest(phoneNumber, currentTariffsVersion, _deviceMetricsProvider.Get(deviceId), DateTimeOffset.Now);
		ServerResponse serverResponse = await _server.Login(request, cancel);
		_isLoggedIn = true;
		Log.Debug($"Logged in: current tariffs version v{currentTariffsVersion}, server tariffs version v{serverResponse.ServerTariffsFileVersion}");
		return serverResponse;
	}

	private async Task LoadTariffsIfNeeded(string phoneNumber, int currentTariffsVersion, CancellationToken cancel)
	{
		GetFilesRequest request = TariffsServerWorkerMapper.NewFilesRequest(phoneNumber, currentTariffsVersion, DateTimeOffset.Now);
		GetFilesResponse getFilesResponse = await _server.GetFiles(request, cancel);
		if (getFilesResponse.TariffsFile != null)
		{
			TransportData data = getFilesResponse.TariffsFile.JsonDeserialize<TransportData>();
			await Save(getFilesResponse.ServerTariffsFileVersion, data, cancel);
		}
	}

	private async Task Save(int newTariffsVersion, TransportData data, CancellationToken cancel)
	{
		if (!(data == null))
		{
			await _rep.UpdateTariffs(new TransportMobileClient.Storage.Tariffs(newTariffsVersion, TariffsServerWorkerMapper.MapToStorageRoutes(data.Trips, data.TripsV2, data.TripsV3), TariffsServerWorkerMapper.MapToStoragePasses(data.LongTicketTypes, data.LongTicketTypesV2, data.LongTicketTypesV3), TariffsServerWorkerMapper.MapToStoragePassRouteLinks(data.LongTicketBindings, data.LongTicketBindingsV2, data.LongTicketBindingsV3)), cancel);
			Log.Debug($"Saved tariffs v{newTariffsVersion}");
		}
	}
}
