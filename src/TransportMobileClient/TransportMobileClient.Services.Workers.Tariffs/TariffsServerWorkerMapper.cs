using System;
using System.Collections.Generic;
using System.Linq;
using Server.Client.Models;
using Server.Client.Models.Data;
using TransportMobileClient.Storage;
using TransportMobileClient.Storage.Zones;
using TransportMobileClient.Utils;

namespace TransportMobileClient.Services.Workers.Tariffs;

internal static class TariffsServerWorkerMapper
{
	public static GetFilesRequest NewFilesRequest(string phoneNumber, int currentTariffsVersion, DateTimeOffset now)
	{
		return new GetFilesRequest
		{
			PhoneNumber = phoneNumber,
			TariffsFileVersion = currentTariffsVersion,
			CurrentVersion = currentTariffsVersion,
			DeviceTime = now
		};
	}

	public static LoginRequest NewLoginRequest(string phoneNumber, int currentTariffsVersion, DeviceData deviceData, DateTimeOffset now)
	{
		return new LoginRequest
		{
			PhoneNumber = phoneNumber,
			TariffsFileVersion = currentTariffsVersion,
			DeviceData = deviceData,
			DeviceTime = now
		};
	}

	public static IEnumerable<Route> MapToStorageRoutes(IEnumerable<Trip> trips, IEnumerable<Trip> tripsV2, IEnumerable<Trip> tripsV3)
	{
		IEnumerable<Route> enumerable = Enumerable.Empty<Route>();
		if (trips != null)
		{
			enumerable = enumerable.Concat(trips.SelectMany(ToMultipleRoutes));
		}
		if (tripsV2 != null)
		{
			enumerable = enumerable.Concat(tripsV2.SelectMany(ToMultipleRoutes));
		}
		if (tripsV3 != null)
		{
			enumerable = enumerable.Concat(tripsV3.SelectMany(ToMultipleRoutes));
		}
		if (!enumerable.Any())
		{
			return null;
		}
		return enumerable;
	}

	private static IEnumerable<Route> ToMultipleRoutes(Trip trip)
	{
		yield return trip.ToRoute();
		foreach (SubTrip subTrip in trip.SubTrips)
		{
			yield return subTrip.ToSubRoute(trip);
		}
	}

	private static Route ToRoute(this Trip x)
	{
		Route route = new Route
		{
			RouteId = x.Id,
			Type = x.Type,
			Price = x.Price.GetValueOrDefault().KopeksToRubs(),
			Category = x.Category,
			RegionId = x.RegionId,
			CarrierId = x.CarrierId,
			CarrierName = x.CarrierName,
			DateStart = x.DateStart,
			DateEnd = x.DateFinish,
			Name = x.Name,
			Number = x.RouteNumberNumericPart,
			Letter = x.RouteNumberLetterPart,
			MinDevVer = x.MinDevVer,
			PayBySbp = x.PayBySbp,
			SubTripRequire = x.SubTripRequire,
			SubTripAskOnline = x.SubTripAskOnline
		};
		ServerZoneTariffs zones = x.Zones;
		route.ZoneInfo = ((zones == null) ? null : zones.ToStorage()?.Serialize());
		return route;
	}

	private static Route ToSubRoute(this SubTrip x, Trip parentTrip)
	{
		Route route = new Route
		{
			RouteId = x.Id,
			ParentRouteId = parentTrip.Id,
			Type = parentTrip.Type,
			Price = (x.Price ?? parentTrip.Price.GetValueOrDefault()).KopeksToRubs(),
			Category = parentTrip.Category,
			RegionId = parentTrip.RegionId,
			CarrierId = parentTrip.CarrierId,
			CarrierName = parentTrip.CarrierName,
			DateStart = (x.DateStart ?? parentTrip.DateStart),
			DateEnd = (x.DateFinish ?? parentTrip.DateFinish),
			Name = x.Name,
			Number = x.RouteNumberNumericPart,
			Letter = x.RouteNumberLetterPart,
			MinDevVer = parentTrip.MinDevVer,
			PayBySbp = parentTrip.PayBySbp,
			SubTripRequire = parentTrip.SubTripRequire,
			SubTripAskOnline = parentTrip.SubTripAskOnline
		};
		ServerZoneTariffs zones = x.Zones;
		route.ZoneInfo = ((zones == null) ? null : zones.ToStorage()?.Serialize());
		return route;
	}

	private static ZoneTariffs ToStorage(this ServerZoneTariffs serverTariffs)
	{
		return new ZoneTariffs
		{
			Stops = serverTariffs.Stops.Select((ServerZoneStop x) => new ZoneStop(x.Number, x.Name)
			{
				SkipForward = x.SkipForward,
				SkipBackward = x.SkipBackWard
			}).ToList(),
			Forward = serverTariffs.TariffForward.ToStorage(),
			Backward = serverTariffs.TariffBackWard.ToStorage()
		};
	}

	private static ZoneDirectionTariff ToStorage(this ServerZoneDirectionTariff tariff)
	{
		return new ZoneDirectionTariff
		{
			Tariffs = tariff.Tariffs.Select((ServerStopTariff x) => new StopTariff
			{
				StopNumber = x.StopNumber,
				RidePrices = x.RidePrices.Select((ServerZoneRidePrice y) => new ZoneRidePrice(y.StopNumber, y.Price)).ToList()
			}).ToList()
		};
	}

	public static IEnumerable<Pass> MapToStoragePasses(IEnumerable<LongTicketType> tickets, IEnumerable<LongTicketType> ticketsV2, IEnumerable<LongTicketType> ticketsV3)
	{
		IEnumerable<Pass> enumerable = Enumerable.Empty<Pass>();
		if (tickets != null)
		{
			enumerable = tickets.Select(NewPass);
		}
		if (ticketsV2 != null)
		{
			enumerable = enumerable.Concat(ticketsV2.Select(NewPass));
		}
		if (ticketsV3 != null)
		{
			enumerable = enumerable.Concat(ticketsV3.Select(NewPass));
		}
		if (!enumerable.Any())
		{
			return null;
		}
		return enumerable;
	}

	private static Pass NewPass(LongTicketType x)
	{
		return new Pass
		{
			Id = x.Id,
			DateAdded = x.DateAdded,
			CarrierId = x.OrganizationId,
			Name = x.Name,
			Description = x.Description,
			ExtendedDescription = x.ExtendedDescription,
			Price = x.Price.KopeksToRubs(),
			IsByCount = x.IsByCount,
			TravelCount = x.TravelCount,
			IsByDate = x.IsByDate,
			DayCount = x.DayCount,
			Priority = x.Priority,
			PropertiesAlgorithm = x.PropertiesAlgorithm,
			IsDelayedActivation = x.IsDelayedActivation,
			MinutesAfterActivation = x.MinutesAfterActivation,
			MinDevVer = x.MinDevVer,
			PayBySbp = x.PayBySbp,
			SubTripRequire = x.SubTripRequire
		};
	}

	public static IEnumerable<PassRouteLink> MapToStoragePassRouteLinks(IEnumerable<LongTicketTypeToRouteBinding> bindings, IEnumerable<LongTicketTypeToRouteBinding> bindingsV2, IEnumerable<LongTicketTypeToRouteBinding> bindingsV3)
	{
		IEnumerable<PassRouteLink> enumerable = Enumerable.Empty<PassRouteLink>();
		if (bindings != null)
		{
			enumerable = bindings.Select(NewPassRouteLink);
		}
		if (bindingsV2 != null)
		{
			enumerable = enumerable.Concat(bindingsV2.Select(NewPassRouteLink));
		}
		if (bindingsV3 != null)
		{
			enumerable = enumerable.Concat(bindingsV3.Select(NewPassRouteLink));
		}
		if (!enumerable.Any())
		{
			return null;
		}
		return enumerable;
	}

	private static PassRouteLink NewPassRouteLink(LongTicketTypeToRouteBinding x)
	{
		return new PassRouteLink
		{
			PassId = x.LongTicketTypeId,
			RouteId = x.RouteFileId
		};
	}
}
