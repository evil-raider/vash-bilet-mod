using System;
using System.Globalization;
using System.Threading.Tasks;
using NLog;
using TransportMobileClient.Events;
using TransportMobileClient.Services;
using TransportMobileClient.Utils;
using Xamarin.Essentials;

namespace TransportMobileClient.Storage;

public class UserDataStorage : IUserDataStorage, ISignatureKeyProvider
{
	private static class Keys
	{
		public const string UnverifiedPhoneNumber = "User.UnverifiedPhoneNumber";

		public const string PhoneNumber = "User.PhoneNumber";

		public const string ClientId = "User.ClientId";

		public const string DeviceId = "User.DeviceId";

		public const string WalletBalance = "User.WalletBalance";

		public const string RegistrationNumber = "User.RegistrationNumber";

		public const string SignatureKey = "User.SignatureKey";

		public const string RegionId = "User.RegionId";

		public const string PreferredBankSchema = "User.PreferredBankSchema";

		public const string IsAutoReplenishmentEnabled = "User.IsAutoReplenishmentEnabled";

		public const string BankCommission = "User.BankCommission";

		public const string TelegramRegLink = "User.Reg.TelegramLink";

		public const string TelegramRegPhoneNumber = "User.Reg.PhoneNumber";
	}

	private static readonly ILogger Log = Logs.Get<UserDataStorage>();

	private readonly TicketRepository _storage;

	private readonly IEvents _events;

	public UserDataStorage(TicketRepository storage, IEvents events)
	{
		_storage = storage;
		_events = events;
	}

	public async Task<bool> HasVerifiedPhoneNumber()
	{
		return await HasPhoneNumberInSecureStorage();
	}

	private async Task<bool> HasPhoneNumberInSecureStorage()
	{
		return await SecureStorage.GetAsync("User.PhoneNumber") != null;
	}

	public async Task SaveVerifiedPhoneNumber(string phoneNumber, string clientId, string deviceId, int registrationNumber)
	{
		await SecureStorage.SetAsync("User.DeviceId", deviceId);
		await SecureStorage.SetAsync("User.ClientId", clientId);
		await SecureStorage.SetAsync("User.RegistrationNumber", registrationNumber.ToString(CultureInfo.InvariantCulture));
		await SecureStorage.SetAsync("User.PhoneNumber", phoneNumber);
	}

	public async Task<string> GetVerifiedPhoneNumber()
	{
		return await SecureStorage.GetAsync("User.PhoneNumber");
	}

	public async Task<bool> HasUnverifiedPhoneNumber()
	{
		return await SecureStorage.GetAsync("User.UnverifiedPhoneNumber") != null;
	}

	public async Task SaveUnverifiedPhoneNumber(string phoneNumber)
	{
		await SecureStorage.SetAsync("User.UnverifiedPhoneNumber", phoneNumber);
	}

	public async Task<string> GetUnverifiedPhoneNumber()
	{
		return await SecureStorage.GetAsync("User.UnverifiedPhoneNumber");
	}

	public async Task<int> GetRegistrationNumber()
	{
		string text = await SecureStorage.GetAsync("User.RegistrationNumber");
		if (text == null)
		{
			return 0;
		}
		try
		{
			return int.Parse(text, CultureInfo.InvariantCulture);
		}
		catch (Exception innerException)
		{
			throw new ApplicationException("Не удалось разобрать '" + text + "' как номер регистрации", innerException);
		}
	}

	public async Task<string> GetClientId()
	{
		return await SecureStorage.GetAsync("User.ClientId");
	}

	public async Task<string> GetDeviceId()
	{
		return await SecureStorage.GetAsync("User.DeviceId");
	}

	public async Task UpdateWalletBalance(decimal walletBalance, DateTimeOffset lastChangedAt)
	{
		await SecureStorage.SetAsync("User.WalletBalance", walletBalance.ToString(CultureInfo.InvariantCulture) + " " + lastChangedAt.ToUnixTimeSeconds().ToString(CultureInfo.InvariantCulture));
	}

	public async Task<WalletBalance> GetWalletServerBalance()
	{
		string text = await SecureStorage.GetAsync("User.WalletBalance");
		if (text == null)
		{
			return null;
		}
		try
		{
			string[] array = text.Split(new string[1] { " " }, StringSplitOptions.RemoveEmptyEntries);
			decimal value = decimal.Parse(array[0], CultureInfo.InvariantCulture);
			DateTimeOffset actualizationDate = DateTimeOffset.FromUnixTimeSeconds(long.Parse(array[1], CultureInfo.InvariantCulture));
			return new WalletBalance(value, actualizationDate);
		}
		catch (Exception innerException)
		{
			throw new ApplicationException("Не удалось разобрать '" + text + "' как баланс кошелька", innerException);
		}
	}

	public async Task<decimal> GetWalletBalance(string phoneNumber)
	{
		WalletBalance walletBalance = await GetWalletServerBalance();
		if (walletBalance == null)
		{
			return 0.00m;
		}
		decimal serverBalance = walletBalance.Value;
		DateTimeOffset actualizationDate = walletBalance.ActualizationDate;
		return serverBalance - await _storage.GetNegativeBalance(phoneNumber, actualizationDate);
	}

	public Task ClearUserData()
	{
		ClearAll();
		return Task.CompletedTask;
	}

	public static void ClearAll()
	{
		SecureStorage.RemoveAll();
	}

	public Task SaveSignatureKey(string signatureKey)
	{
		return SecureStorage.SetAsync("User.SignatureKey", signatureKey);
	}

	public Task<string> GetSignatureKey()
	{
		return SecureStorage.GetAsync("User.SignatureKey");
	}

	public async Task<int> GetRegionId()
	{
		string text = await SecureStorage.GetAsync("User.RegionId");
		if (text == null)
		{
			return 0;
		}
		int num = text.ToIntOrDefault();
		if (num == 0)
		{
			Log.Error("Не удалось разобрать '" + text + "' как код региона");
		}
		return num;
	}

	public async Task SaveRegionId(int regionId)
	{
		await SecureStorage.SetAsync("User.RegionId", regionId.ToString());
		SecureStorage.Remove("User.BankCommission");
		Log.Debug($"Saved region id: {regionId}");
		_events.Publish<SavedRegionIdUpdated>();
	}

	public Task<string> GetPreferredBankSchema()
	{
		return SecureStorage.GetAsync("User.PreferredBankSchema");
	}

	public async Task SavePreferredBankSchema(string schema)
	{
		await SecureStorage.SetAsync("User.PreferredBankSchema", schema);
		Log.Debug("Saved preferred bank schema: " + schema);
	}

	public async Task<bool?> IsAutoReplenishmentEnabled()
	{
		string text = await SecureStorage.GetAsync("User.IsAutoReplenishmentEnabled");
		return (text == null) ? ((bool?)null) : new bool?(bool.Parse(text));
	}

	public async Task SaveAutoReplenishmentEnabled(bool isAutoReplenishmentEnabled)
	{
		await SecureStorage.SetAsync("User.IsAutoReplenishmentEnabled", isAutoReplenishmentEnabled.ToString());
	}

	public async Task<decimal?> GetBankCommission()
	{
		string text = await SecureStorage.GetAsync("User.BankCommission");
		if (text == null)
		{
			return null;
		}
		decimal? result = text.ToDecimalOrNull();
		if (!result.HasValue)
		{
			Log.Error("Не удалось разобрать '" + text + "' как банковскую комиссию");
		}
		return result;
	}

	public async Task SaveBankCommission(decimal commission)
	{
		await SecureStorage.SetAsync("User.BankCommission", commission.ToString(CultureInfo.InvariantCulture));
		Log.Debug($"Saved bank commission: {commission}");
	}

	public async Task SaveTelegramLink(string link, string fullPhoneNumber)
	{
		await SecureStorage.SetAsync("User.Reg.TelegramLink", link);
		await SecureStorage.SetAsync("User.Reg.PhoneNumber", fullPhoneNumber);
	}

	public async Task<TelegramRegInfo> GetTelegramLink()
	{
		string link = await SecureStorage.GetAsync("User.Reg.TelegramLink");
		string text = await SecureStorage.GetAsync("User.Reg.PhoneNumber");
		if (text == null)
		{
			return null;
		}
		return new TelegramRegInfo(link, text);
	}

	public Task DeleteTelegramLink()
	{
		SecureStorage.Remove("User.Reg.PhoneNumber");
		SecureStorage.Remove("User.Reg.TelegramLink");
		return Task.CompletedTask;
	}

	public async Task<bool> CanReplenishCards()
	{
		return await GetRegionId() == 2;
	}
}
