using System;
using SQLite;

namespace TransportMobileClient.Storage;

[Table("ActivePasses")]
public record ActivePass
{
	[PrimaryKey]
	public int Id { get; set; }

	[NotNull]
	public DateTimeOffset DateAdded { get; set; }

	[NotNull]
	public int LongTicketTypeId { get; set; }

	[NotNull]
	public string LongTicketTypeName { get; set; }

	[NotNull]
	public int ClientDeviceId { get; set; }

	[NotNull]
	public string PhoneNumber { get; set; }

	[NotNull]
	public string Serial { get; set; }

	[NotNull]
	public int Number { get; set; }

	[NotNull]
	public decimal PurchasePrice { get; set; }

	public int? RemainingTravelCount { get; set; }

	public int? MaxTravelCount { get; set; }

	public DateTimeOffset? EndDateTime { get; set; }

	public DateTimeOffset? DateFirstUse { get; set; }

	public DateTimeOffset? DateLastUse { get; set; }

	public PassPaymentStatus Status { get; set; }

	[NotNull]
	public DateTimeOffset LastStatusDateTime { get; set; }

	public string ExternalSystemTransactionId { get; set; }

	public string CheckURL { get; set; }

	public bool? CheckStatus { get; set; }

	public Guid? FiscalCheckId { get; set; }

	public string FiscalCheckIdString { get; set; }

	public DateTimeOffset? FiscalizationDate { get; set; }

	public const string TableName = "ActivePasses";
}
