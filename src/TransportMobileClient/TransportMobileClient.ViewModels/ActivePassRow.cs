using System;
using TransportMobileClient.Storage;
using TransportMobileClient.Utils;

namespace TransportMobileClient.ViewModels;

public record ActivePassRow(ActivePass Source, string Description, DateTimeOffset Date, string Region, string Routes, int? RemaingTravelCount, string Name, decimal Price, string RegionName, int TravelCount, bool IsByDate, bool IsDelayedActivation, string ExtendedDescription, DateTimeOffset BeginDateTime, DateTimeOffset? EndDateTime)
{
	public bool IsActivated
	{
		get
		{
			if (IsDelayedActivation)
			{
				return EndDateTime.HasValue;
			}
			return false;
		}
	}

	public bool IsExtendedDescriptionVisible
	{
		get
		{
			if (IsDelayedActivation && !EndDateTime.HasValue)
			{
				return ExtendedDescription.IsNotNullNorEmpty();
			}
			return false;
		}
	}
}
