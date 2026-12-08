using System;
using System.Collections.Generic;
using System.Windows.Input;
using Prism.Commands;
using Prism.Mvvm;
using Prism.Services.Dialogs;

namespace TransportMobileClient.ViewModels;

public class BankSelectionDialogVM : BindableBase, IDialogAware
{
	public static class Params
	{
		public const string Banks = "Banks";

		public const string SelectedBank = "SelectedBank";
	}

	private int _listHeight;

	private List<BankVM> _banks;

	private BankVM _selectedBank;

	public ICommand CloseCmd => new DelegateCommand(Close);

	public int ListHeight
	{
		get
		{
			return _listHeight;
		}
		private set
		{
			SetProperty(ref _listHeight, value, "ListHeight");
		}
	}

	public List<BankVM> Banks
	{
		get
		{
			return _banks;
		}
		private set
		{
			SetProperty(ref _banks, value, "Banks");
		}
	}

	public BankVM SelectedBank
	{
		get
		{
			return _selectedBank;
		}
		set
		{
			SetProperty(ref _selectedBank, value, Close, "SelectedBank");
		}
	}

	public event Action<IDialogParameters> RequestClose;

	public bool CanCloseDialog()
	{
		return true;
	}

	public void OnDialogClosed()
	{
	}

	public void OnDialogOpened(IDialogParameters parameters)
	{
		Banks = parameters.GetValue<List<BankVM>>("Banks");
		int num = ((Banks == null || Banks.Count == 0) ? 1 : Banks.Count);
		int num2 = 10 + 60 * num;
		ListHeight = ((num2 > 450) ? 450 : num2);
	}

	private void Close()
	{
		RequestClose?.Invoke(new DialogParameters { { "SelectedBank", SelectedBank } });
	}
}
