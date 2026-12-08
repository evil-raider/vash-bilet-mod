using System;
using System.Windows.Input;
using Prism.Commands;
using Prism.Mvvm;
using Prism.Services.Dialogs;

namespace TransportMobileClient.ViewModels;

public class PassBuyingConfirmationDialogVM : BindableBase, IDialogAware
{
	public static class Result
	{
		public static string Yes = "Yes";
	}

	private string _name;

	private decimal _price;

	private string _routes;

	private bool _isDirectPayment;

	public ICommand CloseCmd => new DelegateCommand(Close);

	public ICommand BuyPassCmd => new DelegateCommand(BuyPass);

	public string Name
	{
		get
		{
			return _name;
		}
		private set
		{
			SetProperty(ref _name, value, "Name");
		}
	}

	public decimal Price
	{
		get
		{
			return _price;
		}
		private set
		{
			SetProperty(ref _price, value, "Price");
		}
	}

	public string Routes
	{
		get
		{
			return _routes;
		}
		private set
		{
			SetProperty(ref _routes, value, "Routes");
		}
	}

	public bool IsDirectPayment
	{
		get
		{
			return _isDirectPayment;
		}
		private set
		{
			SetProperty(ref _isDirectPayment, value, "IsDirectPayment");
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
		PassForBuyingConfirmationArgs value = parameters.GetValue<PassForBuyingConfirmationArgs>("PassForBuyingConfirmationArgs");
		Name = value.Name;
		Price = value.Price;
		Routes = value.Routes;
		IsDirectPayment = value.IsDirectPayment;
	}

	private void Close()
	{
		CloseWithResult(yes: false);
	}

	private void BuyPass()
	{
		CloseWithResult(yes: true);
	}

	private void CloseWithResult(bool yes)
	{
		RequestClose?.Invoke(new DialogParameters { 
		{
			Result.Yes,
			yes
		} });
	}
}
