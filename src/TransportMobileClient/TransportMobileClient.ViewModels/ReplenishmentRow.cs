using System;
using TransportMobileClient.Storage;

namespace TransportMobileClient.ViewModels;

public record ReplenishmentRow
{
	public object Source { get; }

	public decimal Amount { get; }

	public DateTimeOffset DateStart { get; }

	public string Type { get; }

	public string BankName { get; }

	public bool IsCancelled { get; }

	public ReplenishmentRow(Replenishment replenishment)
	{
		Source = replenishment;
		Amount = replenishment.Amount;
		DateStart = replenishment.DateAdded.ToLocalTime();
		Type = (replenishment.IsAutoReplenishment ? "Автопополнение" : "Пополнение счета");
		BankName = replenishment.BankName;
		IsCancelled = replenishment.IsCancelled();
	}

	public ReplenishmentRow(CardIncrement increment)
	{
		Source = increment;
		Amount = increment.Amount;
		DateStart = increment.DateAdded.ToLocalTime();
		Type = "Пополнение карты";
		BankName = (increment.IsCancelled() ? "Оплата отменена" : (increment.IsProcessing() ? "Ожидает оплаты" : "СБП"));
		IsCancelled = increment.IsCancelled();
	}
}
