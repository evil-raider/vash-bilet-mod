using System.Collections.Generic;
using System.Threading.Tasks;
using TransportMobileClient.ViewModels;

namespace TransportMobileClient;

public interface IAppDialogService
{
	bool IsDialogShown { get; }

	Task ShowInfo(string message);

	Task ShowError(string message);

	Task<bool> AskYesNo(string message);

	Task<RegionVM> ShowRegionSelection(List<RegionVM> regions, bool canCancel = true);

	Task<bool> ShowPassBuyingConfirmation(PassForBuyingConfirmationArgs args);

	Task<BankVM> ShowBankSelection(List<BankVM> banks);
}
