using System;
using System.Globalization;
using Server.Client.Models;
using Server.Client.Models.DirectPayment;
using TransportMobileClient.Storage;
using TransportMobileClient.Utils;

namespace TransportMobileClient.Services.Workers.TicketSender;

internal static class TicketsSenderServerWorkerMapper
{
	public static PaymentRequest NewPaymentRequest(Ticket ticket, int tariffsFileVer, DateTimeOffset now)
	{
		return new PaymentRequest
		{
			ClientOperationId = ticket.TransactionId,
			Amount = ticket.Price.RubsToKopeks(),
			FullPrice = ticket.Price.RubsToKopeks(),
			ItineraryId = ticket.RouteId,
			ItineraryName = ticket.RouteName,
			ItineraryType = ticket.RouteType,
			PhoneNumber = ticket.PhoneNumber,
			OrganizationId = ticket.CarrierId,
			RegionCode = ticket.RegionId,
			EntranceStationName = ticket.StartBusStop,
			ExitStationName = ticket.EndBusStop,
			ZoneEntranceStationNumber = ticket.InStopNumber,
			ZoneExitStationNumber = ticket.OutStopNumber,
			ForwardDirection = ticket.IsForwardDirection,
			VehicleId = ticket.VehicleId,
			TicketSerial = ticket.SerialNumber,
			TicketNumber = ticket.OrderNumber.ToString(CultureInfo.InvariantCulture),
			LongTicketId = ticket.ActivePassId,
			DeviceTime = now,
			TariffsFileVersion = tariffsFileVer
		};
	}

	public static PurchaseLongTicketRequest NewPurchaseLongTicketRequest(Ticket ticket, int tariffsFileVer, DateTimeOffset now)
	{
		return new PurchaseLongTicketRequest
		{
			OperationId = ticket.TransactionId,
			LongTicketTypeId = (ticket.PassId ?? throw new InvalidOperationException("Не удалось создать запрос покупки проездного: отсутствует PassId у билета")),
			Amount = ticket.Price.RubsToKopeks(),
			Series = ticket.SerialNumber,
			Number = ticket.OrderNumber,
			PhoneNumber = ticket.PhoneNumber,
			DeviceTime = now,
			TariffsFileVersion = tariffsFileVer,
			ClientStartOperationTime = ticket.ExpectedTicketStartDateTime
		};
	}

	public static CheckIfPaymentExistsRequest NewCheckIfPaymentExistsRequest(Ticket ticket, int tariffsFileVer, DateTimeOffset now)
	{
		return new CheckIfPaymentExistsRequest
		{
			ClientOperationId = ticket.TransactionId,
			PhoneNumber = ticket.PhoneNumber,
			DeviceTime = now,
			TariffsFileVersion = tariffsFileVer
		};
	}

	public static void UpdateTicketFromResponse(Ticket ticket, PaymentResponse response)
	{
		ticket.ServerId = response.TicketId;
		ticket.PictureId = response.PictureId;
		ticket.PictureColorId = response.PictureColorId;
		ticket.ServerTime = response.ServerTicketTime;
		ticket.CheckUrl = response.CheckURL;
		ticket.State = 1;
	}

	public static void UpdateTicketFromResponse(Ticket ticket, CheckIfPaymentExistsResponse response)
	{
		ticket.ServerId = response.TicketId;
		ticket.PictureId = response.PictureId;
		ticket.PictureColorId = response.PictureColorId;
		ticket.ServerTime = response.ServerTicketTime;
		ticket.CheckUrl = response.CheckURL;
		ticket.State = 1;
	}

	public static void UpdateTicketFromResponse(Ticket ticket, PurchaseLongTicketResponse response)
	{
		ticket.ServerId = response.LongTicketId;
		ticket.ServerTime = response.ServerTicketTime;
		ticket.CheckUrl = response.CheckURL;
		ticket.State = 1;
	}

	public static DirectPaymentStartRequest NewDirectPaymentRequest(Ticket ticket, int tariffsFileVer, DateTimeOffset now)
	{
		return new DirectPaymentStartRequest
		{
			OperationId = ticket.TransactionId,
			Amount = ticket.Price.RubsToKopeks(),
			FullPrice = ticket.Price.RubsToKopeks(),
			ItineraryId = ticket.RouteId,
			ItineraryName = ticket.RouteName,
			ItineraryType = ticket.RouteType,
			PhoneNumber = ticket.PhoneNumber,
			OrganizationId = ticket.CarrierId,
			RegionCode = ticket.RegionId,
			EntranceStationName = ticket.StartBusStop,
			ExitStationName = ticket.EndBusStop,
			ZoneEntranceStationNumber = ticket.InStopNumber,
			ZoneExitStationNumber = ticket.OutStopNumber,
			ForwardDirection = ticket.IsForwardDirection,
			VehicleId = ticket.VehicleId,
			TicketSerial = ticket.SerialNumber,
			TicketNumber = ticket.OrderNumber,
			DeviceTime = now,
			TariffsFileVersion = tariffsFileVer,
			RedirectUrl = "https://vashbilet.online/app"
		};
	}

	public static void UpdateTicketFromResponse(Ticket ticket, DirectPaymentStartResponse response)
	{
		ticket.DirectPaymentId = response.DirectPaymentId;
		ticket.GateUrl = response.GateUrl;
	}

	public static DirectPaymentStartLongTicketRequest NewDirectPaymentLongTicketRequest(Ticket ticket, int tariffsFileVer, DateTimeOffset now)
	{
		return new DirectPaymentStartLongTicketRequest
		{
			OperationId = ticket.TransactionId,
			RegionCode = ticket.RegionId,
			LongTicketTypeId = (ticket.PassId ?? throw new InvalidOperationException("Не удалось создать запрос покупки проездного: отсутствует PassId у билета")),
			Amount = ticket.Price.RubsToKopeks(),
			Series = ticket.SerialNumber,
			Number = ticket.OrderNumber,
			PhoneNumber = ticket.PhoneNumber,
			DeviceTime = now,
			TariffsFileVersion = tariffsFileVer,
			ClientStartOperationTime = ticket.ExpectedTicketStartDateTime,
			RedirectUrl = "https://vashbilet.online/app"
		};
	}

	public static void UpdateTicketFromResponse(Ticket ticket, DirectPaymentStartLongTicketResponse response)
	{
		ticket.DirectPaymentId = response.DirectPaymentId;
		ticket.GateUrl = response.GateUrl;
	}

	public static DirectPaymentStatusRequest NewDirectPaymentStatusRequest(Ticket ticket, int tariffsFileVer, DateTimeOffset now)
	{
		return new DirectPaymentStatusRequest
		{
			DirectPaymentId = ticket.DirectPaymentId.GetValueOrDefault(),
			PhoneNumber = ticket.PhoneNumber,
			DeviceTime = now,
			TariffsFileVersion = tariffsFileVer
		};
	}

	public static bool UpdateTicketFromResponse(Ticket ticket, DirectPaymentStatusResponse response)
	{
		int num = ToTicketState(response.Status);
		if (num < 0)
		{
			return false;
		}
		ticket.ServerId = (response.PaymentId ?? response.LongTicketId)?.ToString();
		ticket.ServerTime = response.TaskCreateTime;
		ticket.CheckUrl = response.CheckURL;
		ticket.PictureId = response.TicketInfo?.PictureId;
		ticket.PictureColorId = response.TicketInfo?.PictureColorId;
		ticket.State = num;
		return true;
	}

	private static int ToTicketState(DirectPaymentStatusEnum? status)
	{
		return status switch
		{
			DirectPaymentStatusEnum.ClientPaymentCompleted => 1, 
			DirectPaymentStatusEnum.MoneyTransferError => 3, 
			DirectPaymentStatusEnum.OperationCancelled => 3, 
			DirectPaymentStatusEnum.ClientCancelRequested => 3, 
			_ => -1, 
		};
	}

	public static DirectPaymentCancelRequest NewDirectPaymentCancelRequest(Ticket ticket, int tariffsFileVer, DateTimeOffset now)
	{
		return new DirectPaymentCancelRequest
		{
			DirectPaymentId = ticket.DirectPaymentId.GetValueOrDefault(),
			PhoneNumber = ticket.PhoneNumber,
			DeviceTime = now,
			TariffsFileVersion = tariffsFileVer
		};
	}
}
