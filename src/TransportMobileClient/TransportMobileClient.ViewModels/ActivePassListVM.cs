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

namespace TransportMobileClient.ViewModels;

public class ActivePassListVM : ViewModelBase, IInitialize, IDestructible
{
	private static readonly ILogger Log = Logs.Get<ActivePassListVM>();

	private readonly ILoadActivePassesInteractor _loadActivePassesInteractor;

	private readonly SqliteRepository _rep;

	private readonly SubscriptionList _subscriptions;

	private bool _isInfoVisible;

	private string _info;

	private List<ActivePassRow> _activePasses = new List<ActivePassRow>();

	private ActivePassRow _selectedActivePass;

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

	public List<ActivePassRow> ActivePasses
	{
		get
		{
			return _activePasses;
		}
		private set
		{
			SetProperty(ref _activePasses, value, "ActivePasses");
		}
	}

	public ActivePassRow SelectedActivePass
	{
		get
		{
			return _selectedActivePass;
		}
		set
		{
			SetProperty(ref _selectedActivePass, value, "SelectedActivePass");
			if (!(SelectedActivePass == null))
			{
				SelectedActivePass = null;
				ShowActivePass(value);
			}
		}
	}

	public ICommand ShowPassesForBuyingCmd => new DelegateCommandAsync(ShowPassesForBuying);

	public ActivePassListVM(CommonServices commonServices, ILoadActivePassesInteractor loadActivePassesInteractor, SqliteRepository rep)
		: base(commonServices)
	{
		_loadActivePassesInteractor = loadActivePassesInteractor;
		_rep = rep;
		_subscriptions = SubscriptionList.New(Events.SubscribeUI<TicketConfirmedEvent>(OnTicketConfirmed), Events.SubscribeUI<ActivePassesUpdated>(OnActivePassesUpdated));
	}

	public void Destroy()
	{
		_subscriptions.RemoveAll();
	}

	public async void Initialize(INavigationParameters ps)
	{
		try
		{
			Info = "Загрузка действующих проездных.\n\nПожалуйста, подождите...";
			IsInfoVisible = true;
			await Update();
		}
		catch (Exception exception)
		{
			Log.Error(exception, "Ошибка загрузки действующих проездных");
			Info = "Ошибка загрузки действующих проездных";
		}
	}

	private async void OnActivePassesUpdated(ActivePassesUpdated ev)
	{
		try
		{
			await Update();
		}
		catch (Exception exception)
		{
			Log.Error(exception, "Ошибка обработки события обновления действующих проездных");
		}
	}

	private async void OnTicketConfirmed(TicketConfirmedEvent ev)
	{
		try
		{
			await Update();
			Events.Publish<ForceActivePassesUpdate>();
		}
		catch (Exception exception)
		{
			Log.Error(exception, $"Ошибка обработки события подтверждения билета: {ev.TicketId}");
		}
	}

	private async Task Update()
	{
		List<ActivePassRow> list = await _loadActivePassesInteractor.Run();
		if (!list.SequenceEqual(ActivePasses))
		{
			ActivePasses = list;
		}
		if (ActivePasses.Count == 0)
		{
			Info = "Нет действующих проездных";
		}
		IsInfoVisible = ActivePasses.Count == 0;
	}

	private async void ShowActivePass(ActivePassRow passRow)
	{
		await Busy.Run(async () =>
		{
			ActivePass pass = passRow.Source;
			Ticket ticket = NewTicket(await _rep.Passes.GetOrgNameForBuyingPassWithoutSelectedRoute(pass.LongTicketTypeId), pass);
			await Navigation.ShowTicket(ticket, TicketVmActionOnConfirmation.None);
		}, (Exception ex) =>
		{
			Log.Error(ex, "Не удалось показать экран для выбранного активного проездного");
		});
	}

	private static Ticket NewTicket(string orgName, ActivePass pass)
	{
		return new Ticket
		{
			OrganizationName = orgName,
			PassId = pass.LongTicketTypeId,
			Price = pass.PurchasePrice,
			SerialNumber = pass.Serial,
			OrderNumber = pass.Number,
			DateStart = pass.LastStatusDateTime,
			CheckUrl = pass.CheckURL,
			ServerId = pass.Id.ToString(),
			State = 1
		};
	}

	private async Task ShowPassesForBuying()
	{
		if (await _rep.KeyValues.AreTariffsLoaded())
		{
			await Busy.Run(() => Navigation.ShowPassesForBuying(fromMenu: false), (Exception ex) =>
			{
				Log.Error(ex, "Не удалось открыть экран списка проездных для покупки");
			});
		}
		else
		{
			await Dialogs.ShowNoTariffsError(Log);
		}
	}
}
