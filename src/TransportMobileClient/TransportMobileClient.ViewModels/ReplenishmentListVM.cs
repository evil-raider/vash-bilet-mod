using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Input;
using NLog;
using Prism.Navigation;
using TransportMobileClient.Events;
using TransportMobileClient.Storage;
using TransportMobileClient.Utils;

namespace TransportMobileClient.ViewModels;

public class ReplenishmentListVM : ViewModelBase, IInitialize, IDestructible
{
	private static readonly ILogger Log = Logs.Get<ReplenishmentListVM>();

	private readonly ILoadReplenishmentGroupsInteractor _loadReplenishmentGroupsInteractor;

	private readonly IUserDataStorage _userData;

	private readonly IMyTimer _timer;

	private decimal _balance;

	private bool _isInfoVisible;

	private string _info;

	private List<ReplenishmentGroup> _groups = new List<ReplenishmentGroup>();

	public decimal Balance
	{
		get
		{
			return _balance;
		}
		private set
		{
			SetProperty(ref _balance, value, "Balance");
		}
	}

	public bool IsInfoVisible
	{
		get
		{
			return _isInfoVisible;
		}
		private set
		{
			SetProperty(ref _isInfoVisible, value, "IsInfoVisible");
		}
	}

	public string Info
	{
		get
		{
			return _info;
		}
		private set
		{
			SetProperty(ref _info, value, "Info");
		}
	}

	public List<ReplenishmentGroup> Groups
	{
		get
		{
			return _groups;
		}
		private set
		{
			SetProperty(ref _groups, value, "Groups");
		}
	}

	public ICommand ShowReplenishmentCmd => new DelegateCommandAsync<ReplenishmentRow>(ShowReplenishment);

	public ReplenishmentListVM(CommonServices commonServices, ILoadReplenishmentGroupsInteractor loadReplenishmentGroupsInteractor, IUserDataStorage userData, IMyTimerFactory timerFactory)
		: base(commonServices)
	{
		_loadReplenishmentGroupsInteractor = loadReplenishmentGroupsInteractor;
		_userData = userData;
		_timer = timerFactory.InUi(RefreshTimerCallback);
	}

	public void Destroy()
	{
		try
		{
			_timer.Dispose();
			Events.Publish<BalanceUpdateRequired>();
		}
		catch (Exception exception)
		{
			Log.Error(exception, "Ошибка деинициализации");
		}
	}

	public async void Initialize(INavigationParameters ps)
	{
		try
		{
			Info = "Загрузка истории пополнений.\n\nПожалуйста, подождите...";
			IsInfoVisible = true;
			await UpdateBalanceAndGroups(isFirstTime: true);
			if (Groups.Count == 0)
			{
				Info = "Пополнения отсутствуют";
			}
			IsInfoVisible = Groups.Count == 0;
		}
		catch (Exception exception)
		{
			Log.Error(exception, "Ошибка загрузки истории пополнений");
			Info = "Не удалось загрузить историю пополнений: проверьте Интернет соединение";
		}
		_timer.ExecuteEvery(TimeSpan.FromSeconds(15.0), TimeSpan.Zero);
	}

	private async void RefreshTimerCallback()
	{
		try
		{
			await UpdateBalanceAndGroups(isFirstTime: false);
		}
		catch (Exception exception)
		{
			Log.Error(exception, "Ошибка обновления истории пополнений");
		}
	}

	private async Task UpdateBalanceAndGroups(bool isFirstTime)
	{
		IUserDataStorage userData = _userData;
		Balance = await userData.GetWalletBalance(await _userData.GetVerifiedPhoneNumber());
		Groups = await _loadReplenishmentGroupsInteractor.Run(isFirstTime);
	}

	private async Task ShowReplenishment(ReplenishmentRow row)
	{
		object source = row.Source;
		CardIncrement increment = source as CardIncrement;
		if ((object)increment != null)
		{
			await Busy.Run(() => Navigation.ShowCardIncrementNextInStack(increment, TicketVmActionOnConfirmation.None, fromMenu: false), (Exception ex) =>
			{
				Log.Error(ex, "Не удалось открыть экран с пополнения карты");
			});
		}
	}
}
