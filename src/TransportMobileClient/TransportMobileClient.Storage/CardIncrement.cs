using System;
using SQLite;

namespace TransportMobileClient.Storage;

[Table("CardIncrements")]
public record CardIncrement
{
	[PrimaryKey]
	public int Id { get; set; }

	[NotNull]
	public DateTimeOffset DateAdded { get; set; }

	[NotNull]
	public DateTimeOffset DateModification { get; set; }

	[NotNull]
	public decimal Amount { get; set; }

	[NotNull]
	public int KindId { get; set; }

	[NotNull]
	public int CardType { get; set; }

	[NotNull]
	public string CardName { get; set; }

	[NotNull]
	public string CardNumber { get; set; }

	public string QrcId { get; set; }

	public string QrData { get; set; }

	[NotNull]
	public CardIncrementTaskStatesEnm Status { get; set; }

	[NotNull]
	public string StatusDesc { get; set; }

	public string CheckURL { get; set; }

	[NotNull]
	public string PhoneNumber { get; set; }

	[NotNull]
	public string OrganizationName { get; set; }

	public const string TableName = "CardIncrements";

	public bool IsProcessing()
	{
		if (!IsCancelled())
		{
			return !IsConfirmed();
		}
		return false;
	}

	public bool IsCancelled()
	{
		return Status == CardIncrementTaskStatesEnm.PaymentDeclined;
	}

	public bool IsConfirmed()
	{
		return Status == CardIncrementTaskStatesEnm.PaymentSendToASOP;
	}
}
