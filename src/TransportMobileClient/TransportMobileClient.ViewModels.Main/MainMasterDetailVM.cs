using System;
using System.Threading.Tasks;
using System.Windows.Input;
using NLog;
using Prism.Navigation;
using TransportMobileClient.Events;
using TransportMobileClient.Services.Workers;
using TransportMobileClient.Storage;
using TransportMobileClient.Utils;

namespace TransportMobileClient.ViewModels.Main;

public class MainMasterDetailVM : ViewModelBase, IDestructible
{
	private static readonly ILogger Log = Logs.Get<MainMasterDetailVM>();

	private readonly IUserDataStorage _userData;

	private readonly IBackgroundTaskManagerActor _worker;

	private readonly SqliteRepository _rep;

	private readonly SubscriptionList _subscriptions;

	private bool _isLoggedOut;

	private bool _canShowCardReplenishment;

	public string PhoneNumber { get; private set; }

	public ICommand ShowMainPageCmd => new DelegateCommandAsync(ShowMainPage);

	public ICommand ShowTicketsCmd => new DelegateCommandAsync(ShowTickets);

	public ICommand ShowActivePassesCmd => new DelegateCommandAsync(ShowActivePasses);

	public ICommand ShowPassesForBuyingCmd => new DelegateCommandAsync(ShowPassesForBuying);

	public bool CanShowCardReplenishment
	{
		get
		{
			return _canShowCardReplenishment;
		}
		set
		{
			SetProperty(ref _canShowCardReplenishment, value, "CanShowCardReplenishment");
		}
	}

	public ICommand ShowCardReplenishmentCmd => new DelegateCommandAsync(ShowCardReplenishment);

	public ICommand ShowReplenishmentsCmd => new DelegateCommandAsync(ShowReplenishments);

	public ICommand ShowSupportCmd => new DelegateCommandAsync(ShowSupport);

	public ICommand CloseAccountCmd => new DelegateCommandAsync(CloseAccount);

	public ICommand ShowSettingsCmd => new DelegateCommandAsync(ShowSettings);

	public ICommand ShowTicketSymbolDemoCmd => new DelegateCommandAsync(ShowTicketSymbolDemo);

	public ICommand LogoutCmd => new DelegateCommandAsync(LogoutWithConfirmation);

	private readonly AutoBuyFlowCoordinator _autoBuyFlow;

	public MainMasterDetailVM(CommonServices commonServices, IUserDataStorage userData, IBackgroundTaskManagerActor worker, SqliteRepository rep, AutoBuyFlowCoordinator autoBuyFlow)
		: base(commonServices)
	{
		_userData = userData;
		_worker = worker;
		_rep = rep;
		_autoBuyFlow = autoBuyFlow;
		LoadPhoneNumber();
		Log.Debug("MainMasterDetailVM(): starting background services");
		_worker.Start();
		_subscriptions = SubscriptionList.New(Events.SubscribeUI<TicketCancelledEvent>(OnTicketCancelled), Events.SubscribeUI<LogoutMandatedByServerEvent>(OnLogoutMandatedByServer), Events.SubscribeUI<SavedRegionIdUpdated>(OnRegionIdUpdated));
	}

	public void Destroy()
	{
		_subscriptions.RemoveAll();
	}

	private async void LoadPhoneNumber()
	{
		_ = 1;
		try
		{
			PhoneNumber = await _userData.GetVerifiedPhoneNumber();
			CanShowCardReplenishment = await _userData.CanReplenishCards();
		}
		catch (Exception exception)
		{
			Log.Error(exception, "PhoneNumber retrieval failed");
		}
	}

	private async void OnLogoutMandatedByServer(LogoutMandatedByServerEvent ev)
	{
		_ = 1;
		try
		{
			if (!_isLoggedOut)
			{
				_isLoggedOut = true;
				await Dialogs.ShowError(ev.Reason);
				await LogoutNoConfirmation();
			}
		}
		catch (Exception exception)
		{
			Log.Error(exception, "Не удалось выполнить логаут по требованию сервера");
		}
	}

	private async void OnTicketCancelled(TicketCancelledEvent ev)
	{
		_ = 1;
		try
		{
			if (!_isLoggedOut)
			{
				_isLoggedOut = ev.ShouldLogout;
				string text = (ev.Ticket.IsPassForBuying ? "проездного" : "билета");
				await Dialogs.ShowError("Ошибка оформления " + text + ".\n" + ev.Reason);
				if (ev.ShouldLogout)
				{
					await LogoutNoConfirmation();
				}
			}
		}
		catch (Exception exception)
		{
			Log.Error(exception, "Ошибка обработки события отмены билета");
		}
	}

	private async void OnRegionIdUpdated(SavedRegionIdUpdated obj)
	{
		CanShowCardReplenishment = await _userData.CanReplenishCards();
	}

	private Task ShowMainPage()
	{
		return Busy.Run(() => Navigation.ShowMain(showChooseRegion: false), (Exception ex) =>
		{
			Log.Error(ex, "Ошибка перехода на главный экран");
		});
	}

	private Task ShowTickets()
	{
		return Busy.Run(() => Navigation.ShowTickets(PhoneNumber), (Exception ex) =>
		{
			Log.Error(ex, "Ошибка перехода на экран со списком билетов");
		});
	}

	private Task ShowActivePasses()
	{
		return Busy.Run(() => Navigation.ShowActivePasses(fromMenu: true), (Exception ex) =>
		{
			Log.Error(ex, "Ошибка перехода на экран со списком действующих проездных");
		});
	}

	private async Task ShowPassesForBuying()
	{
		if (await _rep.KeyValues.AreTariffsLoaded())
		{
			await Busy.Run(() => Navigation.ShowPassesForBuying(fromMenu: true), (Exception ex) =>
			{
				Log.Error(ex, "Ошибка перехода на экран со списком проездных для покупки");
			});
		}
		else
		{
			await Dialogs.ShowNoTariffsError(Log);
		}
	}

	private async Task ShowCardReplenishment()
	{
		if (await _rep.KeyValues.AreTariffsLoaded())
		{
			await Busy.Run(async () =>
			{
				string phoneNumber = await _userData.GetVerifiedPhoneNumber();
				CardIncrement cardIncrement = await _rep.CardIncrements.GetLastCardIncrement(phoneNumber);
				if ((object)cardIncrement == null || !cardIncrement.IsProcessing())
				{
					await Navigation.ShowCardReplenishment(fromMenu: true);
				}
				else
				{
					await Navigation.ShowCardIncrementNextInStack(cardIncrement, TicketVmActionOnConfirmation.None, fromMenu: true);
				}
			}, (Exception ex) =>
			{
				Log.Error(ex, "Ошибка перехода на экран с пополнением карты");
			});
		}
		else
		{
			await Dialogs.ShowNoTariffsError(Log);
		}
	}

	private Task ShowReplenishments()
	{
		return Busy.Run(() => Navigation.ShowReplenishments(fromMenu: true), (Exception ex) =>
		{
			Log.Error(ex, "Ошибка перехода на экран истории пополнений");
		});
	}

	private Task ShowSupport()
	{
		return Busy.Run(Navigation.ShowSupport, (Exception ex) =>
		{
			Log.Error(ex, "Ошибка перехода на экран техподдержки");
		});
	}

	private Task CloseAccount()
	{
		return Busy.Run(Navigation.ShowAccountClosing, (Exception ex) =>
		{
			Log.Error(ex, "Ошибка перехода на экран закрытия аккаунта");
		});
	}

	private async Task ShowSettings()
	{
		if (await _rep.KeyValues.AreTariffsLoaded())
		{
			await Busy.Run(Navigation.ShowSettings, (Exception ex) =>
			{
				Log.Error(ex, "Ошибка перехода на экран настроек");
			});
		}
		else
		{
			await Dialogs.ShowNoTariffsError(Log);
		}
	}

	private Task ShowTicketSymbolDemo()
	{
		return Busy.Run(Navigation.ShowTicketSymbolDemo, (Exception ex) =>
		{
			Log.Error(ex, "Ошибка перехода на экран демо символов");
		});
	}

	private Task LogoutNoConfirmation()
	{
		return Logout(shouldConfirmLogout: false);
	}

	private Task LogoutWithConfirmation()
	{
		return Logout(shouldConfirmLogout: true);
	}

	private async Task Logout(bool shouldConfirmLogout)
	{
		if (IsBusy)
		{
			return;
		}
		try
		{
			if (shouldConfirmLogout && !(await Dialogs.AskYesNo("Вы уверены, что хотите выйти?\nПосле выхода необходимо снова будет подтвердить телефон.")))
			{
				return;
			}
			_autoBuyFlow.Clear();
			await Busy.Show("Выход...");
			Log.Debug("Logout(): stopping background services");
			_worker.Stop();
			await _userData.ClearUserData();
			await _rep.Replenishments.DeleteAll();
			State.ResetMain();
			await Navigation.ShowPhoneVerification();
			Log.Debug("Logged out");
		}
		catch (Exception exception)
		{
			Log.Error(exception, "Не удалось выполнить выход");
			await Busy.Hide();
		}
	}
}
