using System;
using System.Text;
using SQLite;
using TransportMobileClient.Utils;

namespace TransportMobileClient.Storage;

[Table("Tickets")]
public record Ticket
{
	[PrimaryKey]
	[AutoIncrement]
	public int Id { get; set; }

	[NotNull]
	public int RegionId { get; set; }

	[NotNull]
	public int CarrierId { get; set; }

	[NotNull]
	public int RouteId { get; set; }

	[NotNull]
	public Guid TransactionId { get; set; }

	[NotNull]
	public string RouteName { get; set; }

	[NotNull]
	public string PhoneNumber { get; set; }

	[NotNull]
	public string SerialNumber { get; set; }

	[NotNull]
	public int OrderNumber { get; set; }

	[NotNull]
	public string OrganizationName { get; set; }

	public int? TransportType { get; set; }

	[NotNull]
	public int RouteType { get; set; }

	[NotNull]
	public DateTimeOffset DateStart { get; set; }

	[NotNull]
	public decimal Price { get; set; }

	public string StartBusStop { get; set; }

	public string EndBusStop { get; set; }

	public int? InStopNumber { get; set; }

	public int? OutStopNumber { get; set; }

	public bool? IsForwardDirection { get; set; }

	[NotNull]
	public string VehicleId { get; set; }

	[NotNull]
	public string WalletNumber { get; set; }

	[NotNull]
	public int State { get; set; }

	public string ServerId { get; set; }

	public string PictureId { get; set; }

	public string PictureColorId { get; set; }

	public DateTimeOffset? ServerTime { get; set; }

	public string CheckUrl { get; set; }

	public int? PassId { get; set; }

	public int? ActivePassId { get; set; }

	public DateTimeOffset? ExpectedTicketStartDateTime { get; set; }

	public bool IsDirectPayment { get; set; }

	public int? DirectPaymentId { get; set; }

	public string GateUrl { get; set; }

	public bool IsShort => !PassId.HasValue;

	public bool IsLong => PassId.HasValue;

	public bool IsPassForBuying
	{
		get
		{
			if (IsLong)
			{
				return !ActivePassId.HasValue;
			}
			return false;
		}
	}

	public bool IsPassForPayment
	{
		get
		{
			if (IsLong)
			{
				return ActivePassId.HasValue;
			}
			return false;
		}
	}

	public bool IsProcessing
	{
		get
		{
			if (!IsCancelled)
			{
				return ServerId.IsNullOrEmpty();
			}
			return false;
		}
	}

	public bool IsCancelled => State == 3;

	public bool IsCancellationRequested => State == 2;

	public string GetRouteNumberOrFullName()
	{
		if (RouteName == null)
		{
			return string.Empty;
		}
		if (!RouteName.StartsWith("№"))
		{
			return RouteName;
		}
		return RouteName.Split(new char[1] { ' ' }, 2)[0];
	}

	public string GetMaskedSerialNumber()
	{
		if (SerialNumber.Length <= 7)
		{
			return SerialNumber;
		}
		return new StringBuilder(SerialNumber)
		{
			[6] = '*',
			[7] = '*'
		}.ToString();
	}
}
