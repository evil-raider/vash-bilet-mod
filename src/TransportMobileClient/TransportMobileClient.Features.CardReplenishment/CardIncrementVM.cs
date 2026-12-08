using System;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows.Input;
using NLog;
using Prism.Navigation;
using TransportMobileClient.Events;
using TransportMobileClient.Storage;
using TransportMobileClient.Utils;
using TransportMobileClient.ViewModels;

namespace TransportMobileClient.Features.CardReplenishment;

public class CardIncrementVM : ViewModelBase, IInitializeAsync, IDestructible
{
	private static readonly ILogger Log = Logs.Get<CardIncrementVM>();

	private readonly SqliteRepository _rep;

	private readonly OpenSbpUrl _openSbpUrl;

	private CardIncrementVmData _data;

	private bool _wasSbpUrlOpened;

	private SubscriptionList _subscriptions;

	private string _orgName;

	private bool _isTicketProcessing;

	private string _ticketProcessingText;

	private string _ticketProcessedText;

	private string _ticketCanceledText;

	private TicketStates _ticketState;

	private DateTimeOffset _operationDateTime;

	private string _operationId;

	private string _cardNumber;

	private decimal _incrementSum;

	private bool _canShowCheck;

	private bool _canCancel;

	private CardIncrement Operation => _data.Increment;

	public string OrgName
	{
		get
		{
			return _orgName;
		}
		private set
		{
			SetProperty(ref _orgName, value, "OrgName");
		}
	}

	public bool IsTicketProcessing
	{
		get
		{
			return _isTicketProcessing;
		}
		private set
		{
			SetProperty(ref _isTicketProcessing, value, "IsTicketProcessing");
		}
	}

	public string TicketProcessingText
	{
		get
		{
			return _ticketProcessingText;
		}
		private set
		{
			SetProperty(ref _ticketProcessingText, value, "TicketProcessingText");
		}
	}

	public string TicketProcessedText
	{
		get
		{
			return _ticketProcessedText;
		}
		private set
		{
			SetProperty(ref _ticketProcessedText, value, "TicketProcessedText");
		}
	}

	public string TicketCanceledText
	{
		get
		{
			return _ticketCanceledText;
		}
		private set
		{
			SetProperty(ref _ticketCanceledText, value, "TicketCanceledText");
		}
	}

	public TicketStates TicketState
	{
		get
		{
			return _ticketState;
		}
		private set
		{
			SetProperty(ref _ticketState, value, "TicketState");
		}
	}

	public DateTimeOffset OperationDateTime
	{
		get
		{
			return _operationDateTime;
		}
		private set
		{
			SetProperty(ref _operationDateTime, value, "OperationDateTime");
		}
	}

	public string OperationId
	{
		get
		{
			return _operationId;
		}
		private set
		{
			SetProperty(ref _operationId, value, "OperationId");
		}
	}

	public string CardNumber
	{
		get
		{
			return _cardNumber;
		}
		private set
		{
			SetProperty(ref _cardNumber, value, "CardNumber");
		}
	}

	public decimal IncrementSum
	{
		get
		{
			return _incrementSum;
		}
		private set
		{
			SetProperty(ref _incrementSum, value, "IncrementSum");
		}
	}

	public bool CanShowCheck
	{
		get
		{
			return _canShowCheck;
		}
		private set
		{
			SetProperty(ref _canShowCheck, value, "CanShowCheck");
		}
	}

	public bool CanCancel
	{
		get
		{
			return _canCancel;
		}
		private set
		{
			SetProperty(ref _canCancel, value, "CanCancel");
		}
	}

	public ICommand ShowCheckCmd => new DelegateCommandAsync(ShowCheck).ObservesCanExecute(() => CanShowCheck);

	public ICommand CancelCmd => new DelegateCommandAsync(Cancel).ObservesCanExecute(() => CanCancel);

	public CardIncrementVM(CommonServices commonServices, SqliteRepository rep, OpenSbpUrl openSbpUrl)
		: base(commonServices)
	{
		_rep = rep;
		_openSbpUrl = openSbpUrl;
	}

	public async Task InitializeAsync(INavigationParameters ps)
	{
		try
		{
			Log.Debug("InitializeAsync() started");
			InitFromNavigationParams(ps);
			InitIndependentFromPass();
			Update();
			await InitIfTicketIsProcessing();
			Log.Debug("InitializeAsync() finished");
		}
		catch (Exception exception)
		{
			Log.Error(exception, "Не удалось выполнить инициализацию экрана билета");
		}
	}

	private void InitFromNavigationParams(INavigationParameters ps)
	{
		_data = ps.GetValue<CardIncrementVmData>("Data");
	}

	private void InitIndependentFromPass()
	{
		OrgName = Operation.OrganizationName;
		OperationDateTime = Operation.DateAdded.ToLocalTime();
		OperationId = Operation.Id.ToString(CultureInfo.InvariantCulture);
		CardNumber = Operation.CardNumber;
		IncrementSum = Operation.Amount;
		IsTicketProcessing = Operation.IsProcessing();
		CanCancel = false;
		CanShowCheck = Operation.IsConfirmed() && Operation.CheckURL != null;
		TicketState = CardIncrementStatusToTicketState(Operation.Status);
		TicketProcessingText = Operation.StatusDesc;
		TicketProcessedText = Operation.StatusDesc;
		TicketCanceledText = Operation.StatusDesc;
	}

	private TicketStates CardIncrementStatusToTicketState(CardIncrementTaskStatesEnm ticketStatus)
	{
		return ticketStatus switch
		{
			CardIncrementTaskStatesEnm.New => TicketStates.Unsent, 
			CardIncrementTaskStatesEnm.NewWaitForLink => TicketStates.Unsent, 
			CardIncrementTaskStatesEnm.WaitPayment => TicketStates.Unsent, 
			CardIncrementTaskStatesEnm.PaymentReceived => TicketStates.Unsent, 
			CardIncrementTaskStatesEnm.SubTaskCreated => TicketStates.Unsent, 
			CardIncrementTaskStatesEnm.PaymentSendToASOP => TicketStates.Confirmed, 
			CardIncrementTaskStatesEnm.PaymentDeclined => TicketStates.Cancelled, 
			_ => throw new ArgumentOutOfRangeException("ticketStatus", ticketStatus, null), 
		};
	}

	private async Task InitIfTicketIsProcessing()
	{
		if (Operation.IsProcessing())
		{
			_subscriptions = SubscriptionList.New(Events.SubscribeUI<CardIncrementStateUpdatedEvent>(OnTicketCancelled));
			await UpdateTicketAsync();
			await NavigateToSbpReplenishmentIfNeeded();
		}
	}

	public void Destroy()
	{
		UnsubscribeAllEvents();
	}

	private async void OnTicketCancelled(CardIncrementStateUpdatedEvent ev)
	{
		try
		{
			if (ev.Operation.Id == Operation.Id)
			{
				Log.Debug($"Card increment status updated: Id={ev.Operation.Id} Status={ev.Operation.Status}, {ev.Operation.StatusDesc}");
				await UpdateTicketAsync();
			}
		}
		catch (Exception exception)
		{
			Log.Error(exception, "Ошибка обработки события отмены билета");
		}
	}

	private async Task UpdateTicketAsync()
	{
		CardIncrement cardIncrement = await _rep.CardIncrements.ById(Operation.Id);
		if (cardIncrement != null)
		{
			_data = _data with
			{
				Increment = cardIncrement
			};
			Update();
		}
	}

	private void Update()
	{
		TicketState = CardIncrementStatusToTicketState(Operation.Status);
		TicketProcessingText = Operation.StatusDesc;
		TicketProcessedText = Operation.StatusDesc;
		TicketCanceledText = Operation.StatusDesc;
		IsTicketProcessing = Operation.IsProcessing();
		CanShowCheck = Operation.IsConfirmed() && Operation.CheckURL != null;
		Log.Debug("Card increment updated: " + $"TicketState={TicketState} " + $"DateStart={OperationDateTime} ");
	}

	private async Task NavigateToSbpReplenishmentIfNeeded()
	{
		if (Operation.IsProcessing() && Operation.QrData != null && !_wasSbpUrlOpened)
		{
			_wasSbpUrlOpened = true;
			Log.Debug("Получена ссылка '" + Operation.QrData + "' для пополнения карты через СБП");
			await _openSbpUrl.Invoke(Operation.QrData);
		}
	}

	private void UnsubscribeAllEvents()
	{
		_subscriptions?.RemoveAll();
		_subscriptions = null;
	}

	private Task ShowCheck()
	{
		return Busy.Run(() => Navigation.ShowTicketCheck(Operation.CheckURL), (Exception ex) =>
		{
			Log.Error(ex, "Не удалось открыть экран чека билета");
		});
	}

	private Task Cancel()
	{
		return Busy.Run(() => Task.CompletedTask, (Exception ex) =>
		{
			Log.Error(ex, "Не удалось отменить билет");
		});
	}
}
