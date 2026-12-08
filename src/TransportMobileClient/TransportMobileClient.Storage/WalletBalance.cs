using System;

namespace TransportMobileClient.Storage;

public class WalletBalance
{
	public decimal Value { get; }

	public DateTimeOffset ActualizationDate { get; }

	public WalletBalance(decimal value, DateTimeOffset actualizationDate)
	{
		Value = value;
		ActualizationDate = actualizationDate;
	}
}
