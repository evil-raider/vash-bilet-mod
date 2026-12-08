using TransportMobileClient.Utils;

namespace TransportMobileClient.Features.CardReplenishment;

public class KnownCardModel
{
	public string Number { get; }

	public bool IsVisible { get; }

	public KnownCardModel(string number)
	{
		Number = number;
		IsVisible = number.IsNotNullNorEmpty();
	}
}
