using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using NLog;
using Prism.Commands;
using Prism.Navigation;
using TransportMobileClient.Utils;
using TransportMobileClient.ViewModels;

namespace TransportMobileClient.Features.CardReplenishment;

public class CardReplenishmentVM : ViewModelBase, IInitializeAsync
{
	private const string CardPaymentLicenseUrl = "https://litepass.online/qrsterlitamak";

	private static readonly ILogger Log = Logs.Get<CardReplenishmentVM>();

	private readonly CardIncrementInteractor _interactor;

	private readonly ILauncher _launcher;

	private KnownCardModel _knownCard1 = new KnownCardModel(null);

	private KnownCardModel _knownCard2 = new KnownCardModel(null);

	private KnownCardModel _knownCard3 = new KnownCardModel(null);

	private string _cardNumber = string.Empty;

	private string _amount = string.Empty;

	private bool _canRegister;

	private bool _isCardNumberValid;

	private bool _isAmountValid;

	private bool _isLicenseRead;

	private bool _hasSavedLongCardNumber;

	public KnownCardModel KnownCard1
	{
		get
		{
			return _knownCard1;
		}
		set
		{
			SetProperty(ref _knownCard1, value, Update, "KnownCard1");
		}
	}

	public KnownCardModel KnownCard2
	{
		get
		{
			return _knownCard2;
		}
		set
		{
			SetProperty(ref _knownCard2, value, Update, "KnownCard2");
		}
	}

	public KnownCardModel KnownCard3
	{
		get
		{
			return _knownCard3;
		}
		set
		{
			SetProperty(ref _knownCard3, value, Update, "KnownCard3");
		}
	}

	public string CardNumber
	{
		get
		{
			return _cardNumber;
		}
		set
		{
			SetProperty(ref _cardNumber, value, Update, "CardNumber");
		}
	}

	public string Amount
	{
		get
		{
			return _amount;
		}
		set
		{
			SetProperty(ref _amount, value, Update, "Amount");
		}
	}

	public bool CanRegister
	{
		get
		{
			return _canRegister;
		}
		private set
		{
			SetProperty(ref _canRegister, value, "CanRegister");
		}
	}

	public bool IsCardNumberValid
	{
		get
		{
			return _isCardNumberValid;
		}
		private set
		{
			SetProperty(ref _isCardNumberValid, value, "IsCardNumberValid");
		}
	}

	public bool IsAmountValid
	{
		get
		{
			return _isAmountValid;
		}
		private set
		{
			SetProperty(ref _isAmountValid, value, Update, "IsAmountValid");
		}
	}

	public bool IsLicenseRead
	{
		get
		{
			return _isLicenseRead;
		}
		set
		{
			SetProperty(ref _isLicenseRead, value, Update, "IsLicenseRead");
		}
	}

	public bool HasSavedLongCardNumber
	{
		get
		{
			return _hasSavedLongCardNumber;
		}
		set
		{
			SetProperty(ref _hasSavedLongCardNumber, value, Update, "HasSavedLongCardNumber");
		}
	}

	public ICommand ShowLicenseCmd => new DelegateCommandAsync(ShowLicense);

	public ICommand SetAmountCmd => new DelegateCommand<string>(SetAmount);

	public ICommand SetCardNumberCmd => new DelegateCommand<string>(SetCardNumber);

	public ICommand ShowHistoryCmd => new DelegateCommandAsync(ShowHistory);

	public ICommand RegisterCmd => new DelegateCommandAsync(Register).ObservesCanExecute(() => CanRegister);

	public event Action ValidCodeEntered = () =>
	{
	};

	public CardReplenishmentVM(CommonServices commonServices, CardIncrementInteractor interactor, ILauncher launcher)
		: base(commonServices)
	{
		_interactor = interactor;
		_launcher = launcher;
		_interactor.SetBusyVM(Busy);
	}

	public async Task InitializeAsync(INavigationParameters parameters)
	{
		IReadOnlyList<string> source = await _interactor.GetKnownLastCards();
		KnownCard1 = new KnownCardModel(source.FirstOrDefault());
		KnownCard2 = new KnownCardModel(source.Skip(1).FirstOrDefault());
		KnownCard3 = new KnownCardModel(source.Skip(2).FirstOrDefault());
		HasSavedLongCardNumber = source.Take(2).Any((string x) => x.Length > 8);
	}

	private Task ShowLicense()
	{
		return Busy.Run(() => _launcher.OpenAsync("https://litepass.online/qrsterlitamak"), (Exception ex) =>
		{
			Log.Error(ex, "Не удалось открыть экран с лицензией");
		});
	}

	private void SetAmount(string value)
	{
		Amount = value;
	}

	private void SetCardNumber(string value)
	{
		CardNumber = value;
	}

	private Task ShowHistory()
	{
		return Busy.Run(() => Navigation.ShowReplenishments(fromMenu: false), (Exception ex) =>
		{
			Log.Error(ex, "Не удалось открыть экран с лицензией");
		});
	}

	private async Task Register()
	{
		if (!IsBusy)
		{
			string text = TryConvertAmountToNumber(out var amount);
			if (!string.IsNullOrEmpty(text))
			{
				await Dialogs.ShowError(text);
			}
			else
			{
				await _interactor.Run(CardNumber, amount, TicketVmActionOnConfirmation.None);
			}
		}
	}

	private string TryConvertAmountToNumber(out int amount)
	{
		if (!int.TryParse(Amount, out amount))
		{
			return "Неверный формат суммы. Введите целое число.";
		}
		amount *= 100;
		return string.Empty;
	}

	private void Update()
	{
		IsCardNumberValid = IsCardNumberValidImpl();
		IsAmountValid = IsAmountValidImpl();
		CanRegister = IsCardNumberValid && IsAmountValid && IsLicenseRead;
		if (CanRegister)
		{
			ValidCodeEntered();
		}
	}

	private bool IsCardNumberValidImpl()
	{
		string cardNumber = CardNumber;
		if (cardNumber == null || cardNumber.Length != 8)
		{
			string cardNumber2 = CardNumber;
			if (cardNumber2 == null)
			{
				return false;
			}
			return cardNumber2.Length == 14;
		}
		return true;
	}

	private bool IsAmountValidImpl()
	{
		if (int.TryParse(Amount, out var result))
		{
			return result != 0;
		}
		return false;
	}
}
