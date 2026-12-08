using SQLite;

namespace TransportMobileClient.Storage;

[Table("PassRouteLinks")]
public record PassRouteLink
{
	public int PassId { get; set; }

	public int RouteId { get; set; }

	public const string TableName = "PassRouteLinks";
}
