using System.Collections.Generic;
using System.Threading.Tasks;
using Prism.Services;
using Prism.Services.Dialogs;
using TransportMobileClient.Services;
using TransportMobileClient.ViewModels;

namespace TransportMobileClient;

internal class AppDialogService : IAppDialogService
{
	private readonly IPageDialogService _pageDialogService;

	private readonly IDialogService _dialogService;

	private readonly IKeyboard _keyboard;

	public bool IsDialogShown { get; private set; }

	public AppDialogService(IPageDialogService pageDialogService, IDialogService dialogService, IKeyboard keyboard)
	{
		_pageDialogService = pageDialogService;
		_dialogService = dialogService;
		_keyboard = keyboard;
	}

	public Task ShowInfo(string message)
	{
		return ShowDialog(message, isError: false);
	}

	public Task ShowError(string message)
	{
		return ShowDialog(message, isError: true);
	}

	private Task ShowDialog(string message, bool isError)
	{
		IsDialogShown = true;
		_keyboard.HideKeyboard();
		TaskCompletionSource<object> tcs = new TaskCompletionSource<object>();
		_dialogService.ShowDialog("InfoDialog", new DialogParameters
		{
			{ "Message", message },
			{ "IsErrorMessage", isError },
			{ "Header", "Ваш Билет" }
		}, (IDialogResult r) =>
		{
			IsDialogShown = false;
			if (r.Exception == null)
			{
				tcs.SetResult(null);
			}
			else
			{
				tcs.SetException(r.Exception);
			}
		});
		return tcs.Task;
	}

	public Task<bool> AskYesNo(string message)
	{
		_keyboard.HideKeyboard();
		return _pageDialogService.ShowYesNo(message);
	}

	public Task<RegionVM> ShowRegionSelection(List<RegionVM> regions, bool canCancel)
	{
		IsDialogShown = true;
		_keyboard.HideKeyboard();
		TaskCompletionSource<RegionVM> tcs = new TaskCompletionSource<RegionVM>();
		DialogParameters parameters = new DialogParameters
		{
			{ "Regions", regions },
			{ "CanCancel", canCancel }
		};
		_dialogService.ShowDialog("RegionSelectionDialog", parameters, (IDialogResult r) =>
		{
			IsDialogShown = false;
			if (r.Exception == null)
			{
				tcs.SetResult(r.Parameters.TryGetValue<RegionVM>("SelectedRegion", out var value) ? value : null);
			}
			else
			{
				tcs.SetException(r.Exception);
			}
		});
		return tcs.Task;
	}

	public Task<bool> ShowPassBuyingConfirmation(PassForBuyingConfirmationArgs args)
	{
		IsDialogShown = true;
		_keyboard.HideKeyboard();
		TaskCompletionSource<bool> tcs = new TaskCompletionSource<bool>();
		DialogParameters parameters = new DialogParameters { { "PassForBuyingConfirmationArgs", args } };
		_dialogService.ShowDialog("PassBuyingConfirmationDialog", parameters, (IDialogResult r) =>
		{
			IsDialogShown = false;
			if (r.Exception == null)
			{
				tcs.SetResult(r.Parameters.GetValue<bool>(PassBuyingConfirmationDialogVM.Result.Yes));
			}
			else
			{
				tcs.SetException(r.Exception);
			}
		});
		return tcs.Task;
	}

	public Task<BankVM> ShowBankSelection(List<BankVM> banks)
	{
		IsDialogShown = true;
		_keyboard.HideKeyboard();
		TaskCompletionSource<BankVM> tcs = new TaskCompletionSource<BankVM>();
		DialogParameters parameters = new DialogParameters { { "Banks", banks } };
		_dialogService.ShowDialog("BankSelectionDialog", parameters, (IDialogResult r) =>
		{
			IsDialogShown = false;
			if (r.Exception == null)
			{
				tcs.SetResult(r.Parameters.TryGetValue<BankVM>("SelectedBank", out var value) ? value : null);
			}
			else
			{
				tcs.SetException(r.Exception);
			}
		});
		return tcs.Task;
	}
}
