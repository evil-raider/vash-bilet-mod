using System;
using System.Threading.Tasks;
using NLog;
using Server.Client;
using Server.Client.Models;
using TransportMobileClient.Storage;
using TransportMobileClient.Utils;

namespace TransportMobileClient.ViewModels.Main;

public class AutoReplenishmentInteractor
{
	private static readonly ILogger Log = Logs.Get<AutoReplenishmentInteractor>();

	private static readonly TimeSpan Cooldown = TimeSpan.FromSeconds(60);

	private readonly AutoReplenishmentSettingsService _settingsService;

	private readonly IServerClient _server;

	private readonly IUserDataStorage _userData;

	private readonly SqliteRepository _rep;

	private readonly OpenSbpUrl _openSbpUrl;

	private bool _inFlight;

	private DateTime _lastTriggeredUtc = DateTime.MinValue;

	public AutoReplenishmentInteractor(AutoReplenishmentSettingsService settingsService, IServerClient server, IUserDataStorage userData, SqliteRepository rep, OpenSbpUrl openSbpUrl)
	{
		_settingsService = settingsService;
		_server = server;
		_userData = userData;
		_rep = rep;
		_openSbpUrl = openSbpUrl;
	}

	public async Task<bool> TryTriggerIfNeededAsync(decimal currentBalanceRubles, int? overrideAmountRubles = null)
	{
		if (_inFlight)
		{
			return false;
		}

		AutoReplenishmentSettings settings = await _settingsService.GetAsync();
		int amountRubles;
		if (overrideAmountRubles.HasValue)
		{
			amountRubles = AutoReplenishmentSettingsService.ClampAmount(overrideAmountRubles.Value);
		}
		else
		{
			if (!settings.IsEnabled || settings.Mode != AutoReplenishmentMode.ByThreshold)
			{
				return false;
			}
			if (currentBalanceRubles >= settings.ThresholdRubles)
			{
				return false;
			}
			if (DateTime.UtcNow - _lastTriggeredUtc < Cooldown)
			{
				Log.Debug("AutoReplenishment skipped due to cooldown");
				return false;
			}
			amountRubles = AutoReplenishmentSettingsService.ClampAmount(settings.AmountRubles);
		}

		string phoneNumber = await _userData.GetVerifiedPhoneNumber();
		if (string.IsNullOrWhiteSpace(phoneNumber))
		{
			return false;
		}
		int regionId = await _userData.GetRegionId();
		if (regionId <= 0)
		{
			return false;
		}

		_inFlight = true;
		try
		{
			int tariffsFileVersion = await _rep.KeyValues.GetInt("TariffsFileVersion", -1);
			StartReplenishmentRequest request = new StartReplenishmentRequest
			{
				Amount = amountRubles * 100,
				ClientTransactionId = "1",
				DeviceTime = DateTimeOffset.Now,
				PhoneNumber = phoneNumber,
				TariffsFileVersion = tariffsFileVersion,
				Source = ReplenishmentSource.SBP,
				RegionCode = regionId,
				RedirectUrl = "https://vashbilet.online/app"
			};
			Log.Debug($"AutoReplenishment: starting SBP replenishment for {amountRubles} RUB (balance={currentBalanceRubles}, override={overrideAmountRubles})");
			StartReplenishmentResponse response = await _server.StartReplenishment(request);
			if (string.IsNullOrWhiteSpace(response?.GateUrl))
			{
				Log.Error("AutoReplenishment: GateUrl is null/empty");
				return false;
			}
			_lastTriggeredUtc = DateTime.UtcNow;
			await _openSbpUrl.Invoke(response.GateUrl);
			return true;
		}
		catch (Exception exception)
		{
			Log.Error(exception, "AutoReplenishment failed");
			return false;
		}
		finally
		{
			_inFlight = false;
		}
	}
}
