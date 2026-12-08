using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using NLog;
using Server.Client;
using Server.Client.Models;
using TransportMobileClient.Storage;
using TransportMobileClient.Utils;

namespace TransportMobileClient.ViewModels;

public class LoadReplenishmentGroupsInteractor : InteractorBase, ILoadReplenishmentGroupsInteractor, IInteractorBase
{
	private record NewReplenishmentsLoadingResult(Replenishment[] Value, bool WasError);

	private record NewCardIncrementsLoadingResult(CardIncrement[] Value, bool WasError);

	private static readonly ILogger Log = Logs.Get<LoadReplenishmentGroupsInteractor>();

	private static readonly CultureInfo RuCulture = GetRuCulture();

	private readonly SqliteRepository _rep;

	private readonly IUserDataStorage _userData;

	private readonly IServerClient _server;

	public LoadReplenishmentGroupsInteractor(SqliteRepository rep, IServerClient server, IUserDataStorage userData)
	{
		_rep = rep;
		_server = server;
		_userData = userData;
	}

	public Task<List<ReplenishmentGroup>> Run(bool isFirstTime)
	{
		return Task.Run(async () =>
		{
			string phoneNumber = await _userData.GetVerifiedPhoneNumber();
			if (isFirstTime)
			{
				List<ReplenishmentGroup> list = await GroupByDateAllSavedReplenishments(phoneNumber);
				if (list.Count > 0)
				{
					return list;
				}
			}
			NewReplenishmentsLoadingResult newReplenishmentsResult = await UpdateReplenishmentsListFromServer(phoneNumber);
			NewCardIncrementsLoadingResult newCardIncrementsResult = await UpdateCardIncrementsListFromServer(phoneNumber);
			List<ReplenishmentGroup> list2 = await GroupByDateAllSavedReplenishments(phoneNumber);
			if (list2.Count == 0 && (newReplenishmentsResult.WasError || newCardIncrementsResult.WasError))
			{
				throw new Exception("Ошибка загрузки истории пополнений с сервера");
			}
			return list2;
		});
	}

	private async Task<NewReplenishmentsLoadingResult> UpdateReplenishmentsListFromServer(string phoneNumber)
	{
		NewReplenishmentsLoadingResult newReplenishmentsResult = await GetNewReplenishments((await GetSavedReplenishmentWithMaxId(phoneNumber))?.Id, phoneNumber);
		if (newReplenishmentsResult.Value.Length != 0)
		{
			await SaveNewReplenishments(newReplenishmentsResult.Value);
		}
		return newReplenishmentsResult;
	}

	private async Task<Replenishment> GetSavedReplenishmentWithMaxId(string phoneNumber)
	{
		return await _rep.Replenishments.WithMaxId(phoneNumber);
	}

	private async Task<NewReplenishmentsLoadingResult> GetNewReplenishments(int? fromId, string phoneNumber)
	{
		try
		{
			return new NewReplenishmentsLoadingResult((await GetReplenishmentsFromServer(phoneNumber, fromId)).Replenishments.Select((ReplenishmentDTO x) => x.ToStorage(phoneNumber)).ToArray(), WasError: false);
		}
		catch (Exception exception)
		{
			Log.Error(exception, "Ошибка загрузки истории пополнений с сервера");
			return new NewReplenishmentsLoadingResult(Array.Empty<Replenishment>(), WasError: true);
		}
	}

	private async Task<GetReplenishmentsResponse> GetReplenishmentsFromServer(string phoneNumber, int? fromId)
	{
		int tariffsFileVersion = await _rep.KeyValues.GetTariffsVersion();
		return await _server.GetReplenishments(new GetReplenishmentsRequest
		{
			FromId = fromId,
			PhoneNumber = phoneNumber,
			TariffsFileVersion = tariffsFileVersion,
			DeviceTime = DateTimeOffset.Now
		}, default);
	}

	private async Task SaveNewReplenishments(IReadOnlyCollection<Replenishment> newReplenishments)
	{
		Log.Debug($"Сохранены новые пополнения в истории пополнений: Count={newReplenishments.Count}");
		await _rep.Replenishments.AddOrReplaceRange(newReplenishments);
	}

	private async Task<NewCardIncrementsLoadingResult> UpdateCardIncrementsListFromServer(string phoneNumber)
	{
		NewCardIncrementsLoadingResult newCardIncrementsResult = await GetNewCardIncrements((await GetSavedCardIncrementWithMaxId(phoneNumber))?.Id, phoneNumber);
		if (newCardIncrementsResult.Value.Length != 0)
		{
			await SaveNewCardIncrements(newCardIncrementsResult.Value);
		}
		return newCardIncrementsResult;
	}

	private async Task<CardIncrement> GetSavedCardIncrementWithMaxId(string phoneNumber)
	{
		return await _rep.CardIncrements.WithMaxId(phoneNumber);
	}

	private async Task<NewCardIncrementsLoadingResult> GetNewCardIncrements(int? fromId, string phoneNumber)
	{
		try
		{
			return new NewCardIncrementsLoadingResult((await GetCardIncrementsFromServer(phoneNumber, fromId)).CardIncrements.Select((CardIncrementDto x) => x.ToStorage(phoneNumber)).ToArray(), WasError: false);
		}
		catch (Exception exception)
		{
			Log.Error(exception, "Ошибка загрузки истории пополнений с сервера");
			return new NewCardIncrementsLoadingResult(Array.Empty<CardIncrement>(), WasError: true);
		}
	}

	private async Task<GetCardIncrementsResponse> GetCardIncrementsFromServer(string phoneNumber, int? fromId)
	{
		int tariffsFileVersion = await _rep.KeyValues.GetTariffsVersion();
		return await _server.GetCardIncrements(new GetCardIncrementsRequest
		{
			FromId = fromId,
			PhoneNumber = phoneNumber,
			TariffsFileVersion = tariffsFileVersion,
			DeviceTime = DateTimeOffset.Now
		}, default);
	}

	private async Task SaveNewCardIncrements(IReadOnlyCollection<CardIncrement> newCardIncrements)
	{
		Log.Debug($"Сохранены новые пополнения карт в истории пополнений: Count={newCardIncrements.Count}");
		await _rep.CardIncrements.AddOrReplaceRange(newCardIncrements);
	}

	private async Task<List<ReplenishmentGroup>> GroupByDateAllSavedReplenishments(string phoneNumber)
	{
		IEnumerable<ReplenishmentRow> replenishmentRows = (await _rep.Replenishments.ByPhone(phoneNumber)).Select((Replenishment x) => new ReplenishmentRow(x));
		IEnumerable<ReplenishmentRow> second = (await _rep.CardIncrements.ByPhone(phoneNumber)).Select((CardIncrement x) => new ReplenishmentRow(x));
		return (from x in replenishmentRows.Union(second)
			group x by GetStartOfMonth(x.DateStart) into x
			orderby x.Key descending
			select new ReplenishmentGroup(GetDateString(x.Key), x)).ToList();
	}

	private static DateTimeOffset GetStartOfMonth(DateTimeOffset date)
	{
		return new DateTimeOffset(date.Year, date.Month, 14, 0, 0, 0, 0, date.Offset);
	}

	private static string GetDateString(DateTimeOffset date)
	{
		string text = date.ToString("MMMM yyyy", RuCulture);
		string text2 = char.ToUpper(text[0]).ToString();
		string text3 = text;
		return text2 + text3.Substring(1, text3.Length - 1);
	}

	private static CultureInfo GetRuCulture()
	{
		try
		{
			return CultureInfo.GetCultureInfo("ru-RU");
		}
		catch (Exception)
		{
			Log.Error("Не удалось получить CultureInfo ru-RU");
			return CultureInfo.CurrentCulture;
		}
	}
}
