using System;
using System.Collections.Generic;
using NLog;
using Prism.Navigation;
using TransportMobileClient.Events;
using TransportMobileClient.Utils;

namespace TransportMobileClient.ViewModels;

public class TicketListVM : ViewModelBase, IInitialize, IDestructible
{
	private static readonly ILogger Log = Logs.Get<TicketListVM>();

	private readonly IGroupTicketsByDateInteractor _groupTicketsByDateInteractor;

	private readonly SubscriptionList _subscriptions;

	private bool _isInfoVisible;

	private string _info;

	private List<TicketGroup> _ticketGroups = new List<TicketGroup>();

	private TicketRow _selectedTicket;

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

	public List<TicketGroup> TicketGroups
	{
		get
		{
			return _ticketGroups;
		}
		private set
		{
			SetProperty(ref _ticketGroups, value, "TicketGroups");
		}
	}

	public TicketRow SelectedTicket
	{
		get
		{
			return _selectedTicket;
		}
		set
		{
			SetProperty(ref _selectedTicket, value, "SelectedTicket");
			if (_selectedTicket != null)
			{
				SelectedTicket = null;
				ShowTicket(value);
			}
		}
	}

	public TicketListVM(CommonServices commonServices, IGroupTicketsByDateInteractor groupTicketsByDateInteractor)
		: base(commonServices)
	{
		_groupTicketsByDateInteractor = groupTicketsByDateInteractor;
		_subscriptions = SubscriptionList.New(Events.SubscribeUI<TicketConfirmedEvent>(OnTicketConfirmed), Events.SubscribeUI<TicketCancelledEvent>(OnTicketCancelled));
	}

	public void Destroy()
	{
		_subscriptions.RemoveAll();
	}

	public async void Initialize(INavigationParameters ps)
	{
		try
		{
			Info = "Загрузка билетов.\n\nПожалуйста, подождите...";
			IsInfoVisible = true;
			string value = ps.GetValue<string>("Phone");
			TicketGroups = await _groupTicketsByDateInteractor.Run(value);
			if (TicketGroups.Count == 0)
			{
				Info = "Оплаченных билетов нет";
			}
			IsInfoVisible = TicketGroups.Count == 0;
		}
		catch (Exception exception)
		{
			Log.Error(exception, "Ошибка загрузки списка билетов");
			Info = "Не удалось загрузить список билетов";
		}
	}

	private void OnTicketConfirmed(TicketConfirmedEvent ev)
	{
		try
		{
			foreach (TicketGroup ticketGroup in TicketGroups)
			{
				foreach (TicketRow item in ticketGroup)
				{
					if (item.Source.Id == ev.TicketId)
					{
						item.UpdateStateToConfirmed();
					}
				}
			}
		}
		catch (Exception exception)
		{
			Log.Error(exception, "Ошибка обработки события подтверждения билета");
		}
	}

	private void OnTicketCancelled(TicketCancelledEvent ev)
	{
		try
		{
			foreach (TicketGroup ticketGroup in TicketGroups)
			{
				foreach (TicketRow item in ticketGroup)
				{
					if (item.Source.Id == ev.TicketId)
					{
						item.UpdateStateToCancelled();
					}
				}
			}
		}
		catch (Exception exception)
		{
			Log.Error(exception, "Ошибка обработки события отмены билета");
		}
	}

	private async void ShowTicket(TicketRow ticket)
	{
		await Busy.Run(() => Navigation.ShowTicket(ticket.Source, TicketVmActionOnConfirmation.None), (Exception ex) =>
		{
			Log.Error(ex, "Не удалось открыть экран билета");
		});
	}
}
