using SQLite;

namespace TransportMobileClient.Storage;

[Table("ActiveSbpSubscriptions")]
public class ActiveSbpSubscription
{
	[PrimaryKey]
	[NotNull]
	public int CarrierId { get; set; }

	[NotNull]
	public string PhoneNumber { get; set; }
}
