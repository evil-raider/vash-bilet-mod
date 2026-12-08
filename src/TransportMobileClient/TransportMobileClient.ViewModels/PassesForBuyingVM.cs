using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using NLog;
using Prism.Navigation;
using TransportMobileClient.Events;
using TransportMobileClient.Storage;
using TransportMobileClient.Utils;
using TransportMobileClient.ViewModels.Main;

namespace TransportMobileClient.ViewModels;

public class PassesForBuyingVM : ViewModelBase, IInitialize, IDestructible
{
	private static readonly ILogger Log = Logs.Get<PassesForBuyingVM>();

	private readonly IUserDataStorage _userData;

	private readonly ILoadPassesForBuyingInteractor _loadPassesInteractor;

	private readonly LoadRegionsInteractor _loadRegionsInteractor;

	private readonly IMainBuyPassInteractor _buyPassInteractor;

	private readonly IGetActivePassWithOverlappingDatesInteractor _getActivePassWithOverlappingDatesInteractor;

	private readonly SubscriptionList _subscriptions;

	private List<PassForBuyingRow> _passesWithoutFilter = new List<PassForBuyingRow>();

	private bool _isInfoVisible;

	private string _info;

	private List<PassForBuyingRow> _passes = new List<PassForBuyingRow>();

	private List<RegionVM> _regions = new List<RegionVM>();

	private RegionVM _selectedRegion;

	public MainBalanceVM BalanceVM { get; }

	public ICommand ChooseRegionCmd => new DelegateCommandAsync(ChooseRegion);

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

	public List<PassForBuyingRow> Passes
	{
		get
		{
			return _passes;
		}
		private set
		{
			SetProperty(ref _passes, value, "Passes");
		}
	}

	public List<RegionVM> Regions
	{
		get
		{
			return _regions;
		}
		private set
		{
			SetProperty(ref _regions, value, "Regions");
		}
	}

	public RegionVM SelectedRegion
	{
		get
		{
			return _selectedRegion;
		}
		set
		{
			SetProperty(ref _selectedRegion, value, OnSelectedRegionChanged, "SelectedRegion");
		}
	}

	public PassesForBuyingVM(CommonServices commonServices, MainBalanceVM balanceVM, IUserDataStorage userData, ILoadPassesForBuyingInteractor loadPassesInteractor, LoadRegionsInteractor loadRegionsInteractor, IMainBuyPassInteractor buyPassInteractor, IGetActivePassWithOverlappingDatesInteractor getActivePassWithOverlappingDatesInteractor)
		: base(commonServices)
	{
		BalanceVM = balanceVM;
		BalanceVM.SetParentBusyVM(Busy);
		_userData = userData;
		_loadPassesInteractor = loadPassesInteractor;
		_loadRegionsInteractor = loadRegionsInteractor;
		_buyPassInteractor = buyPassInteractor;
		_buyPassInteractor.SetBusyVM(Busy);
		_getActivePassWithOverlappingDatesInteractor = getActivePassWithOverlappingDatesInteractor;
		_subscriptions = SubscriptionList.New(Events.SubscribeUI<BalanceUpdatedEvent>(OnBalanceUpdated), Events.SubscribeUI<TicketConfirmedEvent>(OnTicketConfirmed), Events.SubscribeUI<TicketCancelledEvent>(OnTicketCancelled));
	}

	public void Destroy()
	{
		_subscriptions.RemoveAll();
	}

	public async void Initialize(INavigationParameters ps)
	{
		await Update(async () =>
		{
			await UpdateBalance();
			await LoadRegions();
			await LoadPasses();
		});
	}

	private async Task LoadRegions()
	{
		(Regions, SelectedRegion) = await _loadRegionsInteractor.Run();
	}

	private async Task LoadPasses()
	{
		_passesWithoutFilter = await _loadPassesInteractor.Run(BuyPass);
		FilterPassesBySelectedRegion();
	}

	private async Task Update(Func<Task> loadAction)
	{
		try
		{
			Info = "Загрузка проездных.\n\nПожалуйста, подождите...";
			IsInfoVisible = true;
			await loadAction();
			if (Passes.Count == 0)
			{
				Info = ((SelectedRegion == null) ? "Нет доступных проездных" : "Нет доступных проездных для выбранного региона");
			}
			IsInfoVisible = Passes.Count == 0;
		}
		catch (Exception exception)
		{
			Log.Error(exception, "Ошибка загрузки проездных");
			Info = "Ошибка загрузки проездных";
		}
	}

	private void FilterPassesBySelectedRegion()
	{
		Passes = ((SelectedRegion == null) ? _passesWithoutFilter : _passesWithoutFilter.Where((PassForBuyingRow x) => x.RegionId == SelectedRegion.Id).ToList());
	}

	private async void OnBalanceUpdated(BalanceUpdatedEvent ev)
	{
		try
		{
			await UpdateBalance();
			Log.Debug($"Рассчитанный баланс после обновления баланса от сервера: {BalanceVM.Balance}");
		}
		catch (Exception exception)
		{
			Log.Error(exception, "Ошибка обработки события обновления баланса");
		}
	}

	private async void OnTicketConfirmed(TicketConfirmedEvent ev)
	{
		try
		{
			await UpdateBalance();
			Log.Debug($"Рассчитанный баланс после подтверждения билета: {BalanceVM.Balance}");
		}
		catch (Exception exception)
		{
			Log.Error(exception, $"Ошибка обработки события подтверждения билета: {ev.TicketId}");
		}
	}

	private async void OnTicketCancelled(TicketCancelledEvent ev)
	{
		try
		{
			await UpdateBalance();
			Log.Debug($"Рассчитанный баланс после отмены билета: {BalanceVM.Balance}");
		}
		catch (Exception exception)
		{
			Log.Error(exception, "Ошибка обработки события отмены билета");
		}
	}

	private async Task UpdateBalance()
	{
		string phoneNumber = await _userData.GetVerifiedPhoneNumber();
		await BalanceVM.Update(phoneNumber, isRouteSelected: false, 0m, SelectedRegion?.Id ?? 0);
	}

	private async Task ChooseRegion()
	{
		RegionVM regionVM = await Dialogs.ShowRegionSelection(Regions);
		if (regionVM != null)
		{
			SelectedRegion = regionVM;
		}
	}

	private async void OnSelectedRegionChanged()
	{
		await Update(async () =>
		{
			FilterPassesBySelectedRegion();
			await UpdateBalance();
		});
	}

	private async Task BuyPass(PassForBuyingRow row)
	{
		if (row.Price > BalanceVM.Balance && !row.IsDirectPayment)
		{
			Log.Debug($"Недостаточно средств для покупки проездного: id={row.Source.Id} price={row.Price} balance={BalanceVM.Balance} isDirectPayment={row.IsDirectPayment}");
			await Dialogs.ShowInfo("Недостаточно средств для покупки проездного.");
		}
		else
		{
			ActivePass overlappingPass = await _getActivePassWithOverlappingDatesInteractor.Run(row.StartDate, row.EndDate);
			if ((!(overlappingPass != null) || await Dialogs.AskYesNo($"У Вас уже есть проездной, действующий с {overlappingPass.DateAdded:dd.MM.yyyy} по {overlappingPass.EndDateTime:dd.MM.yyyy} Вы действительно хотите приобрести еще один?")) && (!(overlappingPass == null) || (!row.IsByDate && !row.Source.IsDelayedActivation) || await Dialogs.ShowPassBuyingConfirmation(new PassForBuyingConfirmationArgs(row.Name, row.Price, row.Routes, row.IsDirectPayment))))
			{
				await _buyPassInteractor.Run(null, row.Source, TicketVmActionOnConfirmation.ActivePasses, row.StartDate, row.RegionId);
			}
		}
	}
}
