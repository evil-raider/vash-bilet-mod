using System;
using Server.Client.Models;
using TransportMobileClient.Utils;

namespace TransportMobileClient.Storage;

internal static class ReplenishmentMapper
{
	public static Replenishment ToStorage(this ReplenishmentDTO r, string phoneNumber)
	{
		return new Replenishment
		{
			Id = r.Id,
			PhoneNumber = phoneNumber,
			DateAdded = r.DateAdded,
			LastStatusDateTime = r.LastStatusDateTime,
			Amount = r.Amount.KopeksToRubs(),
			IsAutoReplenishment = r.IsAutoReplenishment,
			BankName = r.BankName,
			Status = r.Status.ToStorage()
		};
	}

	public static ReplenishmentStatus ToStorage(this ReplenishmentStatusDTO s)
	{
		return s switch
		{
			ReplenishmentStatusDTO.New => ReplenishmentStatus.New, 
			ReplenishmentStatusDTO.ProcessedSuccess => ReplenishmentStatus.ProcessedSuccess, 
			ReplenishmentStatusDTO.BankError => ReplenishmentStatus.BankError, 
			ReplenishmentStatusDTO.ExternalSystemError => ReplenishmentStatus.ExternalSystemError, 
			ReplenishmentStatusDTO.AutoNew => ReplenishmentStatus.AutoNew, 
			ReplenishmentStatusDTO.AutoSentToBank => ReplenishmentStatus.AutoSentToBank, 
			_ => throw new ArgumentOutOfRangeException("s", s, "Неподдерживаемый статус пополнения"), 
		};
	}
}
