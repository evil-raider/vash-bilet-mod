using System;
using System.Runtime.ExceptionServices;
using System.Threading.Tasks;
using NLog;
using Prism.Navigation;
using Server.Client;
using Server.Client.Models;
using TransportMobileClient.Storage;
using TransportMobileClient.Utils;

namespace TransportMobileClient.ViewModels.Main;

public class MainSelectSubRouteInteractor : InteractorBase
{
	public record AfterRouteSelectionOrPassBuyingResult(bool WithSubRouteSelection, Route ServerSubRoute);

	public record AfterActivePassSelectionResult(bool WithSubRouteSelection, Route ServerSubRoute);

	private static readonly ILogger Log = Logs.Get<MainSelectSubRouteInteractor>();

	private readonly INavigationService _navigation;

	private readonly SqliteRepository _rep;

	private readonly IUserDataStorage _userData;

	private readonly IServerClient _server;

	private readonly IDeviceTime _deviceTime;

	private bool _isGettingSubRouteFromServer;

	public MainSelectSubRouteInteractor(SqliteRepository rep, INavigationService navigation, IUserDataStorage userData, IServerClient server, IDeviceTime deviceTime)
	{
		_navigation = navigation;
		_rep = rep;
		_userData = userData;
		_server = server;
		_deviceTime = deviceTime;
	}

	public async Task<AfterRouteSelectionOrPassBuyingResult> AfterRouteSelectionOrPassBuying(Route route, string vehicleNumber, bool shouldSelectPass, bool passSubTripRequire)
	{
		if (shouldSelectPass)
		{
			Log.Debug($"Сценарий с выбором проездного (RouteId={route.Id}): приложение отображает рутовый маршрут на главном экране, после выбора рутового маршрута НЕ нужно выбирать подмаршрут (ожидаем выбор проездного пользователем)");
			return new AfterRouteSelectionOrPassBuyingResult(WithSubRouteSelection: false, null);
		}
		Log.Debug($"Сценарий без выбора проездного: RouteId={route.RouteId} route.SubTripRequire={route.SubTripRequire} route.SubTripAskOnline={route.SubTripAskOnline} passSubTripRequire={passSubTripRequire}");
		if (!route.SubTripRequire && !passSubTripRequire)
		{
			Log.Debug("route.SubTripRequire == false && passSubTripRequire == false: выбор подмаршрута не требуется");
			return new AfterRouteSelectionOrPassBuyingResult(WithSubRouteSelection: false, null);
		}
		if (_isGettingSubRouteFromServer)
		{
			Log.Debug("_isGettingSubRouteFromServer == true: игнорируем повторную попытку выбора подмаршрута");
			return new AfterRouteSelectionOrPassBuyingResult(WithSubRouteSelection: false, null);
		}
		if (route.SubTripAskOnline && (route.SubTripRequire | passSubTripRequire))
		{
			Log.Debug($"route.SubTripAskOnline == true && (route.SubTripRequire == {route.SubTripRequire} || passSubTripRequire == {passSubTripRequire}): запрашиваем подмаршрут от сервера");
			Route route2 = await GetSubRouteFromServer(route.CarrierId, vehicleNumber);
			if (route2 != null)
			{
				return new AfterRouteSelectionOrPassBuyingResult(WithSubRouteSelection: true, route2);
			}
		}
		await ShowSubRoutes(SubRouteManualSelectionType.NoPassSelection, null);
		return new AfterRouteSelectionOrPassBuyingResult(WithSubRouteSelection: true, null);
	}

	public async Task<AfterActivePassSelectionResult> AfterActivePassSelection(Route route, string vehicleNumber, ActivePass selectedPass)
	{
		Pass pass = await _rep.Passes.ById(selectedPass.LongTicketTypeId);
		Log.Debug($"AfterActivePassSelection(): RouteId={route.RouteId} LongTicketTypeId={selectedPass.LongTicketTypeId} route.SubTripRequire={route.SubTripRequire} route.SubTripAskOnline={route.SubTripAskOnline} pass.SubTripRequire={pass.SubTripRequire}");
		if (!pass.SubTripRequire)
		{
			Log.Debug("Выбор подмаршрута не требуется ни от сервера, ни вручную: pass.SubTripRequire == false");
			return new AfterActivePassSelectionResult(WithSubRouteSelection: false, null);
		}
		if (route.SubTripAskOnline)
		{
			Log.Debug($"pass.SubTripRequire{pass.SubTripRequire} && route.SubTripAskOnline == {route.SubTripAskOnline}: запрашиваем подмаршрут от сервера");
			Route route2 = await GetSubRouteFromServer(route.CarrierId, vehicleNumber);
			if (route2 != null)
			{
				return new AfterActivePassSelectionResult(WithSubRouteSelection: true, route2);
			}
		}
		await ShowSubRoutes(SubRouteManualSelectionType.WithPassSelection, selectedPass);
		return new AfterActivePassSelectionResult(WithSubRouteSelection: true, null);
	}

	private async Task<Route> GetSubRouteFromServer(int carrierId, string vehicleNumber)
	{
		Exception obj = null;
		int num = 0;
		Route result = default;
		try
		{
			_ = 4;
			try
			{
				_isGettingSubRouteFromServer = true;
				await ShowBusy("Загрузка подмаршрута с сервера...");
				IServerClient server = _server;
				GetVehicleRouteRequest getVehicleRouteRequest = new GetVehicleRouteRequest
				{
					CarrierId = carrierId,
					VehicleNumber = vehicleNumber
				};
				GetVehicleRouteRequest getVehicleRouteRequest2 = getVehicleRouteRequest;
				getVehicleRouteRequest2.PhoneNumber = await _userData.GetVerifiedPhoneNumber();
				getVehicleRouteRequest.DeviceTime = _deviceTime.Now();
				GetVehicleRouteRequest getVehicleRouteRequest3 = getVehicleRouteRequest;
				getVehicleRouteRequest3.TariffsFileVersion = await _rep.KeyValues.GetTariffsVersion();
				GetVehicleRouteResponse rsp = await server.GetVehicleRoute(getVehicleRouteRequest, default);
				if (!rsp.RouteDetermined)
				{
					Log.Warn($"Sub route from server not found: CarrierId={carrierId} VehicleNumber={vehicleNumber}");
					result = null;
				}
				else
				{
					Log.Debug($"Sub route from server found: CarrierId={carrierId} VehicleNumber={vehicleNumber} RouteId={rsp.RouteFileId}");
					Route route = await _rep.Routes.Get(new RouteIdentity(carrierId, rsp.RouteFileId));
					if (route == null)
					{
						Log.Warn($"Sub route in db not found: CarrierId={carrierId} RouteId={rsp.RouteFileId}");
					}
					result = route;
				}
			}
			catch (Exception exception)
			{
				Log.Error(exception, "Ошибка получения подмаршрута с сервера");
				result = null;
			}
			num = 1;
		}
		catch (Exception obj2)
		{
			obj = obj2;
		}
		_isGettingSubRouteFromServer = false;
		await HideBusy();
		Exception obj3 = obj;
		if (obj3 != null)
		{
			ExceptionDispatchInfo.Capture(obj3).Throw();
		}
		if (num == 1)
		{
			return result;
		}
		Route result2 = default;
		return result2;
	}

	private async Task ShowSubRoutes(SubRouteManualSelectionType selectionType, ActivePass selectedPass)
	{
		await _navigation.ShowSubRouteSelectionPage(selectionType, selectedPass);
	}
}
