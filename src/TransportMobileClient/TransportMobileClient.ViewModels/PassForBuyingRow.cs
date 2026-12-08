using System;
using System.Threading.Tasks;
using System.Windows.Input;
using TransportMobileClient.Storage;
using TransportMobileClient.Utils;

namespace TransportMobileClient.ViewModels;

public record PassForBuyingRow(Pass Source, string Description, string Region, string Routes, decimal Price, int RegionId, string Name, Func<PassForBuyingRow, Task> OnBuyPass, bool IsByDate, DateTimeOffset StartDate, DateTimeOffset? EndDate, string ExtendedDescription, bool IsDirectPayment)
{
	public bool IsExtendedDescriptionVisible => ExtendedDescription.IsNotNullNorEmpty();

	public ICommand BuyPassCmd => new DelegateCommandAsync(BuyPassImpl);

	private async Task BuyPassImpl()
	{
		await OnBuyPass(this);
	}
}
