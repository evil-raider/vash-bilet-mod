using SQLite;

namespace TransportMobileClient.Storage;

[Table("KeyValues")]
public class KeyValue
{
	public const string TariffsFileVersion = "TariffsFileVersion";

	[PrimaryKey]
	[NotNull]
	public string Key { get; set; }

	public string Value { get; set; }
}
