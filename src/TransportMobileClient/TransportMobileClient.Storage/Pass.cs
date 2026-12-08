using System;
using SQLite;

namespace TransportMobileClient.Storage;

[Table("Passes")]
public record Pass
{
	[PrimaryKey]
	public int Id { get; set; }

	[NotNull]
	public DateTimeOffset DateAdded { get; set; }

	[NotNull]
	public int CarrierId { get; set; }

	[NotNull]
	public string Name { get; set; }

	[NotNull]
	public string Description { get; set; }

	public string ExtendedDescription { get; set; }

	[NotNull]
	public decimal Price { get; set; }

	[NotNull]
	public bool IsByCount { get; set; }

	[NotNull]
	public int TravelCount { get; set; }

	[NotNull]
	public bool IsByDate { get; set; }

	[NotNull]
	public int DayCount { get; set; }

	[NotNull]
	public int Priority { get; set; }

	public int? PropertiesAlgorithm { get; set; }

	[NotNull]
	public bool IsDelayedActivation { get; set; }

	public int? MinutesAfterActivation { get; set; }

	public string MinDevVer { get; set; }

	public bool PayBySbp { get; set; }

	public bool SubTripRequire { get; set; }

	public const string TableName = "Passes";

	public DateTimeOffset? CalculateEndDate(DateTimeOffset startDate)
	{
		if (!IsByDate)
		{
			return null;
		}
		return PropertiesAlgorithm switch
		{
			1 => (DateTimeOffset?)CalculateEndDateAlg1(startDate), 
			2 => CalculateEndDateAlg2(startDate), 
			_ => null, 
		};
	}

	private DateTimeOffset CalculateEndDateAlg1(DateTimeOffset startDate)
	{
		DateTimeOffset dateTimeOffset = startDate.AddDays(DayCount - 1);
		return new DateTimeOffset(dateTimeOffset.Year, dateTimeOffset.Month, dateTimeOffset.Day, 23, 59, 59, startDate.Offset);
	}

	private DateTimeOffset CalculateEndDateAlg2(DateTimeOffset startDate)
	{
		DateTimeOffset dateTimeOffset = startDate.AddMonths(1);
		DateTimeOffset result = new DateTimeOffset(dateTimeOffset.Year, dateTimeOffset.Month, dateTimeOffset.Day, 23, 59, 59, startDate.Offset);
		if (result.Day == startDate.Day)
		{
			return result.AddDays(-1.0);
		}
		return result;
	}
}
