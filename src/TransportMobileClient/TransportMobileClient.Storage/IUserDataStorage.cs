using System;
using System.Threading.Tasks;
using TransportMobileClient.Annotations;
using TransportMobileClient.Services;

namespace TransportMobileClient.Storage;

public interface IUserDataStorage : ISignatureKeyProvider
{
	Task<bool> HasUnverifiedPhoneNumber();

	Task SaveUnverifiedPhoneNumber(string phoneNumber);

	Task<string> GetUnverifiedPhoneNumber();

	Task<bool> HasVerifiedPhoneNumber();

	Task SaveVerifiedPhoneNumber(string phoneNumber, string clientId, string deviceId, int registrationNumber);

	Task<string> GetVerifiedPhoneNumber();

	Task<int> GetRegistrationNumber();

	Task<string> GetClientId();

	Task<string> GetDeviceId();

	Task UpdateWalletBalance(decimal walletBalance, DateTimeOffset lastChangedAt);

	Task<WalletBalance> GetWalletServerBalance();

	Task<decimal> GetWalletBalance(string phoneNumber);

	Task ClearUserData();

	Task SaveSignatureKey(string signatureKey);

	Task<int> GetRegionId();

	Task SaveRegionId(int regionId);

	Task<string> GetPreferredBankSchema();

	Task SavePreferredBankSchema(string schema);

	Task<bool?> IsAutoReplenishmentEnabled();

	Task SaveAutoReplenishmentEnabled(bool isAutoReplenishmentEnabled);

	Task<decimal?> GetBankCommission();

	Task SaveBankCommission(decimal value);

	Task SaveTelegramLink(string link, string fullPhoneNumber);

	[ItemCanBeNull]
	Task<TelegramRegInfo> GetTelegramLink();

	Task DeleteTelegramLink();

	Task<bool> CanReplenishCards();
}
