using System;
using SQLite;

namespace TransportMobileClient.Storage;

[Table("Replenishments")]
public record Replenishment
{
	[PrimaryKey]
	[NotNull]
	public int Id { get; set; }

	[NotNull]
	public string PhoneNumber { get; set; }

	[NotNull]
	public DateTimeOffset DateAdded { get; set; }

	[NotNull]
	public DateTimeOffset LastStatusDateTime { get; set; }

	[NotNull]
	public ReplenishmentStatus Status { get; set; }

	[NotNull]
	public decimal Amount { get; set; }

	[NotNull]
	public bool IsAutoReplenishment { get; set; }

	public string BankName { get; set; }

	public bool IsCancelled()
	{
		if (Status != ReplenishmentStatus.BankError)
		{
			return Status == ReplenishmentStatus.ExternalSystemError;
		}
		return true;
	}
}
