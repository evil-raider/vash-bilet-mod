using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NLog;
using Prism.Navigation;
using Server.Client;
using Server.Client.Models;
using TransportMobileClient.Events;
using TransportMobileClient.Storage;
using TransportMobileClient.Utils;
using TransportMobileClient.ViewModels;
using TransportMobileClient.ViewModels.Main;

namespace TransportMobileClient.Features.CardReplenishment;

public class CardIncrementInteractor : InteractorBase
{
	private class PreconditionException : Exception
	{
		public PreconditionException(string message)
			: base(message)
		{
		}
	}

	private static readonly ILogger Log = Logs.Get<MainBuyPassInteractor>();

	private readonly IUserDataStorage _userData;

	private readonly SqliteRepository _rep;

	private readonly IAppDialogService _dialogs;

	private readonly INavigationService _navigation;

	private readonly IEvents _events;

	private readonly IServerClient _server;

	public CardIncrementInteractor(IUserDataStorage userData, SqliteRepository rep, IAppDialogService dialogs, INavigationService navigation, IEvents events, IServerClient server)
	{
		_userData = userData;
		_rep = rep;
		_dialogs = dialogs;
		_navigation = navigation;
		_events = events;
		_server = server;
	}

	public async Task Run(string cardNumber, int amount, TicketVmActionOnConfirmation onConfirmationAction)
	{
		if (IsBusy)
		{
			return;
		}
		try
		{
			if (cardNumber == null)
			{
				throw new ArgumentNullException("cardNumber");
			}
			await ShowBusy("Пополнение карты...");
			await IncrementImpl(cardNumber, amount, onConfirmationAction);
			await HideBusy();
		}
		catch (PreconditionException ex)
		{
			await HideBusy();
			await _dialogs.ShowError(ex.Message);
		}
		catch (Exception ex2)
		{
			await HideBusy();
			Log.Error(ex2, "Ошибка начала пополнения карты");
			string message = ((ex2 is ResponseErrorException ex3) ? ex3.ErrorDescription : "Нет связи с сервером");
			await _dialogs.ShowError(message);
		}
	}

	private async Task IncrementImpl(string cardNumber, int amount, TicketVmActionOnConfirmation onConfirmationAction)
	{
		string phoneNumber = await _userData.GetVerifiedPhoneNumber();
		CheckPreconditions((await _rep.CardIncrements.GetLastCardIncrement(phoneNumber))?.Status);
		CreateCardIncrementRequest request = await CreateStartReplenishmentRq(amount, cardNumber);
		CardIncrement newIncrement = (await _server.CreateCardIncrement(request, default)).IncrementDto.ToStorage(phoneNumber);
		await AddNewIncrement(newIncrement);
		await ShowNewIncrement(newIncrement, onConfirmationAction);
	}

	private static void CheckPreconditions(CardIncrementTaskStatesEnm? lastState)
	{
	}

	private async Task<CreateCardIncrementRequest> CreateStartReplenishmentRq(int amount, string cardNumber)
	{
		string phoneNumber = await _userData.GetVerifiedPhoneNumber();
		int tariffsFileVersion = await _rep.KeyValues.GetInt("TariffsFileVersion", -1);
		return new CreateCardIncrementRequest
		{
			Amount = amount,
			DeviceTime = DateTimeOffset.Now,
			PhoneNumber = phoneNumber,
			TariffsFileVersion = tariffsFileVersion,
			CardNumber = cardNumber,
			KindId = 4002,
			RedirectUri = "https://vashbilet.online/app"
		};
	}

	private async Task AddNewIncrement(CardIncrement newIncrement)
	{
		await _rep.CardIncrements.Add(newIncrement);
		Log.Debug($"Пополнение карты для оформления добавлено в БД-очередь: {newIncrement.CardNumber}.{newIncrement.Id} {newIncrement}");
		_events.Publish(new CardIncrementAddedEvent(newIncrement.Id));
	}

	private Task ShowNewIncrement(CardIncrement increment, TicketVmActionOnConfirmation onConfirmationAction)
	{
		return _navigation.ShowCardIncrement(increment, onConfirmationAction);
	}

	public async Task<IReadOnlyList<string>> GetKnownLastCards()
	{
		string phoneNumber = await _userData.GetVerifiedPhoneNumber();
		return (await _rep.CardIncrements.GetProcessedCardIncrements(phoneNumber)).Select((CardIncrement x) => x.CardNumber).Distinct().Take(3)
			.ToArray();
	}
}
