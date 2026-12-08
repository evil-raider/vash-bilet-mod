namespace TransportMobileClient.Storage.Zones;

public record ZoneStop(int Number, string Name)
{
	public bool? SkipForward { get; set; }

	public bool? SkipBackward { get; set; }
}
