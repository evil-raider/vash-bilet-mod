namespace TransportMobileClient.ViewModels;

public record PayTypeRow(ActivePassRow Pass, PayRow Pay)
{
	public bool IsPass => Pass != null;

	public bool IsPay => Pay != null;
}
