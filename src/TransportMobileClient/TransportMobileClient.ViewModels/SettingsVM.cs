using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using NLog;
using Prism.Navigation;
using Server.Client;
using Server.Client.Models;
using TransportMobileClient.Events;
using TransportMobileClient.Services.BankList;
using TransportMobileClient.Storage;
using TransportMobileClient.Utils;

namespace TransportMobileClient.ViewModels;

public class SettingsVM : ViewModelBase, IInitializeAsync, IDestructible
{
	private static readonly ILogger Log = Logs.Get<SettingsVM>();

	private readonly IUserDataStorage _userData;

	private readonly SqliteRepository _rep;

	private readonly ISetAutoReplenishmentInteractor _setAutoReplenishmentInteractor;

	private readonly IServerClient _server;

	private readonly IBankListLoader _bankListLoader;

	private readonly AutoUseSettingsService _autoUseSettings;

	private readonly AutoBuySettingsService _autoBuySettings;

	private readonly AutoReplenishmentSettingsService _autoReplenishmentSettings;

	private readonly TransportMobileClient.Services.IKeyboard _keyboard;

	private readonly IApp _app;

	private readonly SubscriptionList _subscriptions;

	private readonly List<AutoUseOptionRowVM> _allAutoUseRows = new List<AutoUseOptionRowVM>();

	private readonly List<AutoUseOptionRowVM> _allAutoBuyRows = new List<AutoUseOptionRowVM>();

	private bool _suspendSetters;

	private List<RegionVM> _regions;

	private RegionVM _selectedRegion;

	private List<BankVM> _banks;

	private BankVM _selectedBank;

	private bool _isAutoReplenishmentVisible;

	private bool _isAutoReplenishmentEnabled;

	private bool _isCancelSbpSubscriptionsEnabled;

	private bool _isSbpAutoReplenishmentEnabled;

	private bool _isSbpPassMultipleMode;

	private string _sbpAutoThresholdText = "100";

	private string _sbpAutoAmountText = "200";

	private string _sbpPassMultiplierText = "1";

	public ObservableCollection<AutoUseOptionRowVM> AutoUseOptions { get; } = new ObservableCollection<AutoUseOptionRowVM>();

	public ObservableCollection<AutoUseOptionRowVM> AutoBuyOptions { get; } = new ObservableCollection<AutoUseOptionRowVM>();

	public bool IsSbpAutoReplenishmentEnabled
	{
		get
		{
			return _isSbpAutoReplenishmentEnabled;
		}
		set
		{
			if (SetProperty(ref _isSbpAutoReplenishmentEnabled, value, "IsSbpAutoReplenishmentEnabled"))
			{
				Diag.Write("SettingsVM", $"IsSbpAutoReplenishmentEnabled={value} suspend={_suspendSetters}");
			}
		}
	}

	public bool IsSbpPassMultipleMode
	{
		get
		{
			return _isSbpPassMultipleMode;
		}
		set
		{
			if (SetProperty(ref _isSbpPassMultipleMode, value, "IsSbpPassMultipleMode"))
			{
				Diag.Write("SettingsVM", $"IsSbpPassMultipleMode={value} suspend={_suspendSetters}");
				RaisePropertyChanged("IsSbpThresholdMode");
			}
		}
	}

	public bool IsDiagLoggingEnabled
	{
		get
		{
			return Diag.Enabled;
		}
		set
		{
			if (Diag.Enabled != value)
			{
				Diag.Enabled = value;
				RaisePropertyChanged("IsDiagLoggingEnabled");
			}
		}
	}

	public bool IsSbpThresholdMode => !_isSbpPassMultipleMode;

	public string SbpAutoThresholdText
	{
		get
		{
			return _sbpAutoThresholdText;
		}
		set
		{
			SetProperty(ref _sbpAutoThresholdText, value, "SbpAutoThresholdText");
		}
	}

	public string SbpAutoAmountText
	{
		get
		{
			return _sbpAutoAmountText;
		}
		set
		{
			SetProperty(ref _sbpAutoAmountText, value, "SbpAutoAmountText");
		}
	}

	public string SbpPassMultiplierText
	{
		get
		{
			return _sbpPassMultiplierText;
		}
		set
		{
			SetProperty(ref _sbpPassMultiplierText, value, "SbpPassMultiplierText");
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
			if (!_suspendSetters && SetProperty(ref _selectedRegion, value, "SelectedRegion"))
			{
				RefreshVisibleAutoUseOptions();
				RefreshVisibleAutoBuyOptions();
			}
		}
	}

	public ICommand ChooseRegionCmd => new DelegateCommandAsync(ChooseRegion);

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
			if (!_suspendSetters)
			{
				SetProperty(ref _selectedBank, value, "SelectedBank");
			}
		}
	}

	public ICommand ChooseBankCmd => new DelegateCommandAsync(ChooseBank);

	public bool IsAutoReplenishmentVisible
	{
		get
		{
			return _isAutoReplenishmentVisible;
		}
		private set
		{
			SetProperty(ref _isAutoReplenishmentVisible, value, "IsAutoReplenishmentVisible");
		}
	}

	public bool IsAutoReplenishmentEnabled
	{
		get
		{
			return _isAutoReplenishmentEnabled;
		}
		set
		{
			if (!_suspendSetters)
			{
				if (SetProperty(ref _isAutoReplenishmentEnabled, value, "IsAutoReplenishmentEnabled"))
				{
					Diag.Write("SettingsVM", $"IsAutoReplenishmentEnabled={value}");
				}
			}
		}
	}

	public bool IsCancelSbpSubscriptionsEnabled
	{
		get
		{
			return _isCancelSbpSubscriptionsEnabled;
		}
		private set
		{
			SetProperty(ref _isCancelSbpSubscriptionsEnabled, value, "IsCancelSbpSubscriptionsEnabled");
		}
	}

	public ICommand CancelSbpSubscriptionsCmd => new DelegateCommandAsync(OnCancelSbpSubscriptions).ObservesCanExecute(() => IsCancelSbpSubscriptionsEnabled);

	public ICommand SaveCmd => new DelegateCommandAsync(OnSave);

	public SettingsVM(CommonServices commonServices, IUserDataStorage userData, SqliteRepository rep, ISetAutoReplenishmentInteractor setAutoReplenishmentInteractor, IServerClient server, IBankListLoader bankListLoader, AutoUseSettingsService autoUseSettings, AutoBuySettingsService autoBuySettings, AutoReplenishmentSettingsService autoReplenishmentSettings, TransportMobileClient.Services.IKeyboard keyboard, IApp app)
		: base(commonServices)
	{
		_userData = userData;
		_rep = rep;
		_setAutoReplenishmentInteractor = setAutoReplenishmentInteractor;
		_server = server;
		_bankListLoader = bankListLoader;
		_autoUseSettings = autoUseSettings;
		_autoBuySettings = autoBuySettings;
		_autoReplenishmentSettings = autoReplenishmentSettings;
		_keyboard = keyboard;
		_app = app;
		_subscriptions = SubscriptionList.New(Events.SubscribeUI<ActiveSbpSubscriptionsUpdated>(OnActiveSbpSubscriptionsUpdated));
		Diag.Write("SettingsVM", $"ctor SettingsVM#{Diag.Id(this):X}");
	}

	public async Task InitializeAsync(INavigationParameters parameters)
	{
		_ = 3;
		try
		{
			Diag.Write("SettingsVM", $"InitializeAsync start SettingsVM#{Diag.Id(this):X}");
			await InitRegions();
			await InitBanks();
			await InitAutoReplenishmentFlag();
			await UpdateCancelSbpSubscriptionsEnabled();
			await InitAutoUseOptions();
			await InitAutoBuyOptions();
			await InitSbpAutoReplenishment();
			Diag.Write("SettingsVM", $"InitializeAsync done SettingsVM#{Diag.Id(this):X}");
		}
		catch (Exception exception)
		{
			Log.Error(exception, "Ошибка инициализации экрана настроек");
		}
	}

	private async Task InitSbpAutoReplenishment()
	{
		AutoReplenishmentSettings s = await _autoReplenishmentSettings.GetAsync();
		IsSbpAutoReplenishmentEnabled = s.IsEnabled;
		IsSbpPassMultipleMode = s.Mode == AutoReplenishmentMode.ToPassPriceMultiple;
		SbpAutoThresholdText = s.ThresholdRubles.ToString();
		SbpAutoAmountText = s.AmountRubles.ToString();
		SbpPassMultiplierText = s.PassPriceMultiplier.ToString();
	}

	private Dictionary<int, Pass> _passMap;

	private Dictionary<int, List<Route>> _allowedRoutesByPass;

	private string _pendingSaveWarning;

	private async Task LoadPassDataAsync()
	{
		List<Pass> passes = await _rep.Passes.All();
		List<Pass> filtered = PassVersionFilter.Invoke(passes, _app.VersionName).ToList();
		Dictionary<int, List<Route>> routes = new Dictionary<int, List<Route>>();
		foreach (Pass pass in filtered)
		{
			routes[pass.Id] = await _rep.Passes.AllowedRoutes(pass.Id);
		}
		_passMap = filtered.GroupBy((Pass p) => p.Id).ToDictionary((IGrouping<int, Pass> g) => g.Key, (IGrouping<int, Pass> g) => g.First());
		_allowedRoutesByPass = routes;
	}

	private async Task InitAutoUseOptions()
	{
		_allAutoUseRows.Clear();
		List<AutoUsePriorityItem> items = await _autoUseSettings.GetAllItemsAsync();
		if (_passMap == null)
		{
			await Task.Run((Func<Task>)LoadPassDataAsync);
		}
		Dictionary<int, Pass> passMap = _passMap;

		foreach (AutoUsePriorityItem item in items)
		{
			if (item.Id == AutoUseSettingsService.AccountPaymentOptionId)
			{
				_allAutoUseRows.Add(new AutoUseOptionRowVM(
					AutoUseSettingsService.AccountPaymentOptionId,
					0,
					"Оплата со счёта (без проездного)",
					"Списание с баланса или через СБП, если не хватает",
					item.IsEnabled,
					MoveOptionUp,
					MoveOptionDown));
				continue;
			}

			if (passMap.TryGetValue(item.Id, out Pass pass))
			{
				List<Route> allowedRoutes = _allowedRoutesByPass.TryGetValue(pass.Id, out List<Route> ar) ? ar : new List<Route>();
				int regionId = (allowedRoutes.Count > 0) ? allowedRoutes[0].RegionId : 0;
				string routesText = (allowedRoutes.Count > 0)
					? ("Маршруты: " + string.Join(", ", allowedRoutes.Select((Route x) => $"№{x.Number}{x.Letter}")))
					: "Проездной";
				string title = pass.Description + " — " + pass.Price.Formatted() + " ₽";
				_allAutoUseRows.Add(new AutoUseOptionRowVM(
					pass.Id,
					regionId,
					title,
					routesText,
					item.IsEnabled,
					MoveOptionUp,
					MoveOptionDown));
			}
		}

		RefreshVisibleAutoUseOptions();
	}

	private void RefreshVisibleAutoUseOptions()
	{
		int selectedRegionId = SelectedRegion?.Id ?? 0;
		AutoUseOptions.Clear();
		foreach (AutoUseOptionRowVM row in _allAutoUseRows)
		{
			if (row.Id == AutoUseSettingsService.AccountPaymentOptionId
				|| selectedRegionId == 0
				|| row.RegionId == 0
				|| row.RegionId == selectedRegionId
				|| row.IsEnabled)
			{
				AutoUseOptions.Add(row);
			}
		}
		RecalculateOptionOrder();
	}

	private void MoveOptionUp(AutoUseOptionRowVM row)
	{
		int idx = AutoUseOptions.IndexOf(row);
		if (idx <= 0)
		{
			return;
		}
		AutoUseOptionRowVM prev = AutoUseOptions[idx - 1];
		AutoUseOptions.Move(idx, idx - 1);
		SwapInAllList(row, prev);
		RecalculateOptionOrder();
	}

	private void MoveOptionDown(AutoUseOptionRowVM row)
	{
		int idx = AutoUseOptions.IndexOf(row);
		if (idx < 0 || idx >= AutoUseOptions.Count - 1)
		{
			return;
		}
		AutoUseOptionRowVM next = AutoUseOptions[idx + 1];
		AutoUseOptions.Move(idx, idx + 1);
		SwapInAllList(row, next);
		RecalculateOptionOrder();
	}

	private void SwapInAllList(AutoUseOptionRowVM a, AutoUseOptionRowVM b)
	{
		int ia = _allAutoUseRows.IndexOf(a);
		int ib = _allAutoUseRows.IndexOf(b);
		if (ia >= 0 && ib >= 0)
		{
			_allAutoUseRows[ia] = b;
			_allAutoUseRows[ib] = a;
		}
	}

	private void RecalculateOptionOrder()
	{
		for (int i = 0; i < AutoUseOptions.Count; i++)
		{
			AutoUseOptionRowVM row = AutoUseOptions[i];
			row.OrderNumber = i + 1;
			row.CanMoveUp = i > 0;
			row.CanMoveDown = i < AutoUseOptions.Count - 1;
		}
	}

	private async Task InitRegions()
	{
		Regions = (await _rep.Routes.GetRegionIds()).Select((int id) => new RegionVM(id, RegionMap.GetNameById(id))).ToList();
		int regionId = await _userData.GetRegionId();
		if (regionId > 0)
		{
			SelectedRegion = Regions.FirstOrDefault((RegionVM x) => x.Id == regionId);
			if (SelectedRegion == null)
			{
				Log.Warn($"Сохраненный ранее регион не найден среди всех доступных: RegionId={regionId}");
			}
		}
	}

	private async Task InitBanks()
	{
		Banks = await _bankListLoader.Load();
		string schema = await _userData.GetPreferredBankSchema();
		if (schema.IsNotNullNorEmpty())
		{
			SelectedBank = Banks.FirstOrDefault((BankVM x) => x.Schema == schema);
			if (SelectedBank == null)
			{
				Log.Warn("Сохраненный ранее предпочтительный банк не найден среди всех доступных: Schema=" + schema);
			}
		}
	}

	private async Task InitAutoReplenishmentFlag()
	{
		bool? flag = await _userData.IsAutoReplenishmentEnabled();
		IsAutoReplenishmentVisible = flag.HasValue;
		IsAutoReplenishmentEnabled = flag == true;
	}

	public void Destroy()
	{
		Diag.Write("SettingsVM", $"Destroy SettingsVM#{Diag.Id(this):X}");
		_subscriptions.RemoveAll();
	}

	private async void OnActiveSbpSubscriptionsUpdated(object dummy)
	{
		try
		{
			Log.Debug("OnActiveSbpSubscriptionsUpdated()");
			await UpdateCancelSbpSubscriptionsEnabled();
		}
		catch (Exception exception)
		{
			Log.Error(exception, "Ошибка обработки события обновления активного билета из дб-кеша");
		}
	}

	private async Task UpdateCancelSbpSubscriptionsEnabled()
	{
		ActiveSbpSubscriptionRepository activeSbpSubscriptions = _rep.ActiveSbpSubscriptions;
		IsCancelSbpSubscriptionsEnabled = await activeSbpSubscriptions.Count(await _userData.GetVerifiedPhoneNumber()) > 0;
	}

	private async Task ChooseRegion()
	{
		RegionVM regionVM = await Dialogs.ShowRegionSelection(Regions);
		if (regionVM != null)
		{
			SelectedRegion = regionVM;
		}
	}

	private async Task ChooseBank()
	{
		BankVM bankVM = await Dialogs.ShowBankSelection(Banks);
		if (bankVM != null)
		{
			SelectedBank = bankVM;
		}
	}

	private async Task OnCancelSbpSubscriptions()
	{
		if (!IsBusy)
		{
			try
			{
				await ShowBusy("Отмена подписок СБП");
				IServerClient server = _server;
				StandartRequest standartRequest = new StandartRequest();
				StandartRequest standartRequest2 = standartRequest;
				standartRequest2.PhoneNumber = await _userData.GetVerifiedPhoneNumber();
				StandartRequest standartRequest3 = standartRequest;
				standartRequest3.TariffsFileVersion = await _rep.KeyValues.GetTariffsVersion();
				standartRequest.DeviceTime = DeviceTime.Now();
				await server.UnsubscribeDirectPaymentFromAllCarriers(standartRequest, default);
				await HideBusy();
				await ShowInfo("Подписки СБП успешно отменены");
			}
			catch (Exception exception)
			{
				Log.Error(exception, "Ошибка отмены подписок СБП");
				await HideBusy();
				await ShowError("Ошибка отмены подписок СБП");
			}
		}
	}

	private async Task OnSave()
	{
		if (!IsBusy)
		{
			try
			{
				Diag.Write("SettingsVM", $"OnSave start sbpEnabled={IsSbpAutoReplenishmentEnabled} multMode={IsSbpPassMultipleMode} thr={SbpAutoThresholdText} amt={SbpAutoAmountText} mult={SbpPassMultiplierText}");
				await ShowBusy("Сохранение настроек...");
				_keyboard.HideKeyboard();
				_pendingSaveWarning = null;
				await Save();
				await HideBusy();
				if (!string.IsNullOrEmpty(_pendingSaveWarning))
				{
					string warning = _pendingSaveWarning;
					_pendingSaveWarning = null;
					await ShowInfo(warning);
				}
				Diag.Write("SettingsVM", "OnSave calling GoBackAsync nav=" + Diag.NavStack());
				INavigationResult navRes = await Navigation.GoBackAsync();
				Diag.Write("SettingsVM", $"OnSave GoBackAsync done success={navRes?.Success} ex={navRes?.Exception?.Message} nav={Diag.NavStack()}");
			}
			catch (Exception ex)
			{
				string msg = ((ex is SaveException) ? ex.Message : "Ошибка сохранения настроек");
				Log.Error(ex, msg);
				Diag.WriteNativeException("SettingsVM", "OnSave error", ex);
				await HideBusy();
				await ShowError(msg);
			}
		}
	}

	private async Task Save()
	{
		await SaveRegionId();
		await SaveBankSchema();
		await SaveAutoReplenishmentFlag();
		await SaveAutoUseOptions();
		await SaveAutoBuyOptions();
		await SaveSbpAutoReplenishment();
	}

	private async Task InitAutoBuyOptions()
	{
		_allAutoBuyRows.Clear();
		List<AutoUsePriorityItem> items = await _autoBuySettings.GetAllItemsAsync();
		if (_passMap == null)
		{
			await Task.Run((Func<Task>)LoadPassDataAsync);
		}
		Dictionary<int, Pass> passMap = _passMap;

		foreach (AutoUsePriorityItem item in items)
		{
			if (passMap.TryGetValue(item.Id, out Pass pass))
			{
				List<Route> allowedRoutes = _allowedRoutesByPass.TryGetValue(pass.Id, out List<Route> ar) ? ar : new List<Route>();
				int regionId = (allowedRoutes.Count > 0) ? allowedRoutes[0].RegionId : 0;
				string routesText = (allowedRoutes.Count > 0)
					? ("Маршруты: " + string.Join(", ", allowedRoutes.Select((Route x) => $"№{x.Number}{x.Letter}")))
					: "Проездной";
				string title = pass.Description + " — " + pass.Price.Formatted() + " ₽";
				_allAutoBuyRows.Add(new AutoUseOptionRowVM(
					pass.Id,
					regionId,
					title,
					routesText,
					item.IsEnabled,
					MoveAutoBuyOptionUp,
					MoveAutoBuyOptionDown));
			}
		}

		RefreshVisibleAutoBuyOptions();
	}

	private void RefreshVisibleAutoBuyOptions()
	{
		int selectedRegionId = SelectedRegion?.Id ?? 0;
		AutoBuyOptions.Clear();
		foreach (AutoUseOptionRowVM row in _allAutoBuyRows)
		{
			if (selectedRegionId == 0
				|| row.RegionId == 0
				|| row.RegionId == selectedRegionId
				|| row.IsEnabled)
			{
				AutoBuyOptions.Add(row);
			}
		}
		RecalculateAutoBuyOrder();
	}

	private void MoveAutoBuyOptionUp(AutoUseOptionRowVM row)
	{
		int idx = AutoBuyOptions.IndexOf(row);
		if (idx <= 0)
		{
			return;
		}
		AutoUseOptionRowVM prev = AutoBuyOptions[idx - 1];
		AutoBuyOptions.Move(idx, idx - 1);
		SwapInAutoBuyList(row, prev);
		RecalculateAutoBuyOrder();
	}

	private void MoveAutoBuyOptionDown(AutoUseOptionRowVM row)
	{
		int idx = AutoBuyOptions.IndexOf(row);
		if (idx < 0 || idx >= AutoBuyOptions.Count - 1)
		{
			return;
		}
		AutoUseOptionRowVM next = AutoBuyOptions[idx + 1];
		AutoBuyOptions.Move(idx, idx + 1);
		SwapInAutoBuyList(row, next);
		RecalculateAutoBuyOrder();
	}

	private void SwapInAutoBuyList(AutoUseOptionRowVM a, AutoUseOptionRowVM b)
	{
		int ia = _allAutoBuyRows.IndexOf(a);
		int ib = _allAutoBuyRows.IndexOf(b);
		if (ia >= 0 && ib >= 0)
		{
			_allAutoBuyRows[ia] = b;
			_allAutoBuyRows[ib] = a;
		}
	}

	private void RecalculateAutoBuyOrder()
	{
		for (int i = 0; i < AutoBuyOptions.Count; i++)
		{
			AutoUseOptionRowVM row = AutoBuyOptions[i];
			row.OrderNumber = i + 1;
			row.CanMoveUp = i > 0;
			row.CanMoveDown = i < AutoBuyOptions.Count - 1;
		}
	}

	private async Task SaveAutoBuyOptions()
	{
		if (_allAutoBuyRows.Count == 0)
		{
			return;
		}
		List<AutoUsePriorityItem> items = _allAutoBuyRows.Select((AutoUseOptionRowVM r) => new AutoUsePriorityItem
		{
			Id = r.Id,
			IsEnabled = r.IsEnabled
		}).ToList();
		await _autoBuySettings.SaveAllItemsAsync(items);
	}

	private async Task SaveSbpAutoReplenishment()
	{
		int threshold = ParseFlexibleInt(SbpAutoThresholdText, 100, "Порог баланса");
		int amount = ParseFlexibleInt(SbpAutoAmountText, 200, "Сумма пополнения");
		int mult = ParseFlexibleInt(SbpPassMultiplierText, 1, "Кратность");
		threshold = AutoReplenishmentSettingsService.ClampThreshold(threshold);
		amount = AutoReplenishmentSettingsService.ClampAmount(amount);
		mult = AutoReplenishmentSettingsService.ClampMultiplier(mult);
		SbpAutoThresholdText = threshold.ToString();
		SbpAutoAmountText = amount.ToString();
		SbpPassMultiplierText = mult.ToString();
		_pendingSaveWarning = BuildLimitWarning(mult);
		await _autoReplenishmentSettings.SaveAsync(new AutoReplenishmentSettings
		{
			IsEnabled = IsSbpAutoReplenishmentEnabled,
			Mode = (IsSbpPassMultipleMode ? AutoReplenishmentMode.ToPassPriceMultiple : AutoReplenishmentMode.ByThreshold),
			ThresholdRubles = threshold,
			AmountRubles = amount,
			PassPriceMultiplier = mult
		});
	}

	private static int ParseFlexibleInt(string text, int defaultValue, string fieldName)
	{
		if (string.IsNullOrWhiteSpace(text))
		{
			return defaultValue;
		}
		string cleaned = new string(text.Where((char c) => !char.IsWhiteSpace(c) && c != '₽' && c != 'x' && c != 'X' && c != 'х' && c != 'Х' && c != '*' && c != '×').ToArray());
		cleaned = cleaned.Replace("руб.", "").Replace("руб", "").Replace(',', '.');
		if (cleaned.Length == 0)
		{
			return defaultValue;
		}
		if (decimal.TryParse(cleaned, System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out decimal value))
		{
			value = Math.Truncate(value);
			if (value > 1000000m)
			{
				value = 1000000m;
			}
			if (value < -1000000m)
			{
				value = -1000000m;
			}
			return (int)value;
		}
		throw new SaveException("Поле «" + fieldName + "»: введите целое число");
	}

	private string BuildLimitWarning(int mult)
	{
		if (!IsSbpAutoReplenishmentEnabled || _passMap == null)
		{
			return null;
		}
		List<string> bad = new List<string>();
		foreach (AutoUseOptionRowVM row in _allAutoBuyRows)
		{
			if (!row.IsEnabled || !_passMap.TryGetValue(row.Id, out Pass pass))
			{
				continue;
			}
			decimal need = IsSbpPassMultipleMode ? pass.Price * mult : pass.Price;
			if (need > 3000m)
			{
				bad.Add(pass.Description + " (" + need.Formatted() + " ₽)");
			}
		}
		if (bad.Count == 0)
		{
			return null;
		}
		return "Лимит одного пополнения по СБП — 3000 ₽. Автопополнение может не сработать для: " + string.Join(", ", bad);
	}

	private async Task SaveAutoUseOptions()
	{
		if (_allAutoUseRows.Count == 0)
		{
			return;
		}
		List<AutoUsePriorityItem> items = _allAutoUseRows.Select((AutoUseOptionRowVM r) => new AutoUsePriorityItem
		{
			Id = r.Id,
			IsEnabled = r.IsEnabled
		}).ToList();
		await _autoUseSettings.SaveAllItemsAsync(items);
	}

	private async Task SaveRegionId()
	{
		RegionVM selectedRegion = SelectedRegion;
		if (selectedRegion != null && selectedRegion.Id > 0)
		{
			await _userData.SaveRegionId(SelectedRegion.Id);
		}
	}

	private async Task SaveBankSchema()
	{
		if (SelectedBank?.Schema.IsNotNullNorEmpty() ?? false)
		{
			await _userData.SavePreferredBankSchema(SelectedBank.Schema);
		}
	}

	private async Task SaveAutoReplenishmentFlag()
	{
		if (!IsAutoReplenishmentVisible)
		{
			return;
		}
		bool savedFlag = await _userData.IsAutoReplenishmentEnabled() == true;
		if (IsAutoReplenishmentEnabled == savedFlag)
		{
			return;
		}
		try
		{
			await _setAutoReplenishmentInteractor.Run(IsAutoReplenishmentEnabled);
		}
		catch (Exception)
		{
			IsAutoReplenishmentEnabled = savedFlag;
			throw;
		}
	}

	private async Task ShowError(string msg)
	{
		_suspendSetters = true;
		await Dialogs.ShowError(msg);
		_suspendSetters = false;
	}

	private async Task ShowInfo(string msg)
	{
		_suspendSetters = true;
		await Dialogs.ShowInfo(msg);
		_suspendSetters = false;
	}
}
