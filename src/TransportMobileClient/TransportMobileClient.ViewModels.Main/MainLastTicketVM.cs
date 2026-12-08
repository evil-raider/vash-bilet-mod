using System;
using System.Threading.Tasks;
using System.Windows.Input;
using NLog;
using TransportMobileClient.Storage;
using TransportMobileClient.Utils;

namespace TransportMobileClient.ViewModels.Main;

public class MainLastTicketVM : ViewModelBase
{
	private static readonly ILogger Log = Logs.Get<MainLastTicketVM>();

	private readonly SqliteRepository _rep;

	private readonly IUserDataStorage _userData;

	private bool _isVisible;

	private decimal _amount;

	private DateTimeOffset _date;

	private bool _isPass;

	private bool _isProcessing;

	private string _processingText;

	private string _recentTicketCountText;

	public Ticket LastPaymentTicket { get; private set; }

	public Ticket LastTicket { get; private set; }

	public bool IsVisible
	{
		get
		{
			return _isVisible;
		}
		private set
		{
			SetProperty(ref _isVisible, value, "IsVisible");
			IsVisibleChanged?.Invoke();
		}
	}

	public decimal Amount
	{
		get
		{
			return _amount;
		}
		private set
		{
			SetProperty(ref _amount, value, "Amount");
		}
	}

	public DateTimeOffset Date
	{
		get
		{
			return _date;
		}
		private set
		{
			SetProperty(ref _date, value, "Date");
		}
	}

	public bool IsPass
	{
		get
		{
			return _isPass;
		}
		private set
		{
			SetProperty(ref _isPass, value, "IsPass");
		}
	}

	public bool IsProcessing
	{
		get
		{
			return _isProcessing;
		}
		private set
		{
			SetProperty(ref _isProcessing, value, "IsProcessing");
		}
	}

	public string ProcessingText
	{
		get
		{
			return _processingText;
		}
		private set
		{
			SetProperty(ref _processingText, value, "ProcessingText");
		}
	}

	public string RecentTicketCountText
	{
		get
		{
			return _recentTicketCountText;
		}
		private set
		{
			SetProperty(ref _recentTicketCountText, value, "RecentTicketCountText");
		}
	}

	public ICommand ShowTicketCmd => new DelegateCommandAsync(ShowTicket);

	public ICommand ShowProcessingLastTicketCmd => new DelegateCommandAsync(ShowProcessingLastTicket);

	public event Action IsVisibleChanged;

	public MainLastTicketVM(CommonServices commonServices, SqliteRepository rep, IUserDataStorage userData)
		: base(commonServices)
	{
		_rep = rep;
		_userData = userData;
	}

	public void SetParentBusyVM(BusyVM busy)
	{
		Busy = busy;
	}

	private Task ShowTicket()
	{
		return Busy.Run(async () =>
		{
			if (!(LastPaymentTicket == null))
			{
				await Navigation.ShowTicket(LastPaymentTicket, TicketVmActionOnConfirmation.None);
			}
		}, (Exception ex) =>
		{
			Log.Error(ex, "Ошибка открытия экрана последнего билета");
		});
	}

	private Task ShowProcessingLastTicket()
	{
		return Busy.Run(async () =>
		{
			if (IsProcessing)
			{
				await Navigation.ShowTicket(LastTicket, TicketVmActionOnConfirmation.None);
			}
			else
			{
				string phone = await _userData.GetVerifiedPhoneNumber();
				await Navigation.ShowTicketsListNotTop(phone);
			}
		}, (Exception ex) =>
		{
			Log.Error(ex, "Ошибка открытия экрана оформляемого билета/проездного");
		});
	}

	public async Task Update(string phoneNumber)
	{
		LastTicketForUI lastTicketForUI = await _rep.Tickets.GetLastTicketForUI(phoneNumber, DateTimeOffset.Now.AddHours(-1.0));
		LastPaymentTicket = lastTicketForUI?.UiTicket;
		LastTicket = lastTicketForUI?.Ticket;
		IsProcessing = LastTicket?.IsProcessing ?? false;
		ProcessingText = ((LastTicket?.IsPassForBuying ?? false) ? "проездной оформляется" : "билет оформляется");
		Amount = LastPaymentTicket?.Price ?? 0.00m;
		Date = LastPaymentTicket?.DateStart.ToLocalTime() ?? DateTimeOffset.Now;
		IsVisible = LastPaymentTicket != null;
		IsPass = LastPaymentTicket?.IsLong ?? false;
		RecentTicketCountText = ((IsVisible && lastTicketForUI != null) ? string.Format("{0} {1}", lastTicketForUI.TicketsCount, PluralForm.Generate(lastTicketForUI.TicketsCount, "билет", "билета", "билетов")) : "Нет билетов");
	}
}
