using System;
using SQLite;

namespace TransportMobileClient.Storage;

[Table("Routes")]
public record Route
{
	[PrimaryKey]
	[AutoIncrement]
	public long Id { get; set; }

	[NotNull]
	public int RegionId { get; set; }

	[NotNull]
	public int CarrierId { get; set; }

	[NotNull]
	public string CarrierName { get; set; }

	[NotNull]
	public int RouteId { get; set; }

	[NotNull]
	public string Name { get; set; }

	[NotNull]
	public DateTimeOffset DateStart { get; set; }

	[NotNull]
	public DateTimeOffset DateEnd { get; set; }

	[NotNull]
	public decimal Price { get; set; }

	[NotNull]
	public int Category { get; set; }

	[NotNull]
	public int Type { get; set; }

	public string ZoneInfo { get; set; }

	public int? Number { get; set; }

	public string Letter { get; set; }

	public string MinDevVer { get; set; }

	public bool PayBySbp { get; set; }

	public bool SubTripRequire { get; set; }

	public bool SubTripAskOnline { get; set; }

	public int? ParentRouteId { get; set; }

	[Ignore]
	public bool IsSubRoute => ParentRouteId.HasValue;

	[Ignore]
	public bool HasZones => ZoneInfo != null;

	public const string TableName = "Routes";

	public RouteIdentity GetIdentity()
	{
		return new RouteIdentity(CarrierId, RouteId);
	}
}
