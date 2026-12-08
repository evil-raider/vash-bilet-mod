using System;
using System.Runtime.ExceptionServices;
using System.Threading;
using System.Threading.Tasks;
using NLog;
using Server.Client;
using Server.Client.Models;
using TransportMobileClient.Events;
using TransportMobileClient.Storage;
using TransportMobileClient.Utils;

namespace TransportMobileClient.Services.Workers;

public class BalanceUpdaterServerWorker
{
	private static readonly ILogger Log = Logs.Get<BalanceUpdaterServerWorker>();

	private static readonly TimeSpan IntervalBetweenIterations = TimeSpan.FromSeconds(30.0);

	private readonly IServerClient _server;

	private readonly IUserDataStorage _userData;

	private readonly IEvents _events;

	private readonly INotificationManager _notificationManager;

	private readonly ITasking _tasking;

	private readonly SqliteRepository _rep;

	private CancellationTokenSource _loopCts;

	private Task _loopTask;

	private CancellationTokenSource _forceNext;

	private IDisposable _balanceUpdateRequiredSubscription;

	public BalanceUpdaterServerWorker(SqliteRepository rep, IServerClient server, IUserDataStorage userData, IEvents events, INotificationManager notificationManager, ITasking tasking)
	{
		_rep = rep;
		_server = server;
		_userData = userData;
		_events = events;
		_notificationManager = notificationManager;
		_tasking = tasking;
	}

	public Task Start()
	{
		if (_loopTask != null)
		{
			return _loopTask;
		}
		_loopCts?.Dispose();
		_loopCts = new CancellationTokenSource();
		RecreateForceNext();
		_balanceUpdateRequiredSubscription = _events.Subscribe((BalanceUpdateRequired _) =>
		{
			Log.Debug("Получен запрос на форсированное обновление баланса");
			_forceNext?.Cancel();
		});
		return _loopTask = Task.Run(() => Loop(_loopCts.Token));
	}

	public async Task Stop()
	{
		_loopCts.Cancel();
		_forceNext?.Cancel();
		await _loopTask;
		_loopTask = null;
		_balanceUpdateRequiredSubscription.Dispose();
		_balanceUpdateRequiredSubscription = null;
		Log.Debug("! Фоновый запрос баланса завершен");
	}

	private async Task Loop(CancellationToken cancellation)
	{
		_ = 8;
		try
		{
			await WaitBeforeLoop(cancellation);
			while (!cancellation.IsCancellationRequested)
			{
				Exception obj = null;
				try
				{
					_ = 6;
					try
					{
						string phoneNumber = await _userData.GetVerifiedPhoneNumber();
						cancellation.ThrowIfCancellationRequested();
						WalletBalance balance = await _userData.GetWalletServerBalance();
						cancellation.ThrowIfCancellationRequested();
						try
						{
							int tariffsFileVersion = await _rep.KeyValues.GetInt("TariffsFileVersion", -1);
							GetBalanceResponse response = await _server.GetBalance(new GetBalanceRequest
							{
								PhoneNumber = phoneNumber,
								DeviceTime = DateTimeOffset.Now,
								TariffsFileVersion = tariffsFileVersion,
								Force = true
							}, cancellation);
							_notificationManager.ShowIcon();
							await SaveAutoReplenishmentFlagIfNotAlready(response.IsAutoReplenishmentEnabled, cancellation);
							decimal newBalance = response.Balance.KopeksToRubs();
							DateTimeOffset actualizationDate = response.BalanceActualizationDateTime;
							if (balance == null || balance.Value != newBalance || balance.ActualizationDate != actualizationDate)
							{
								await _userData.UpdateWalletBalance(newBalance, actualizationDate);
								bool isInitialBalanceUpdate = balance == null;
								decimal num2 = ((!isInitialBalanceUpdate) ? (await _rep.Tickets.GetNegativeConfirmedBalance(phoneNumber, balance.ActualizationDate, actualizationDate)) : 0m);
								decimal num3 = num2;
								decimal incrementSum = newBalance - (balance?.Value ?? 0m) + num3;
								balance = new WalletBalance(newBalance, actualizationDate);
								_events.Publish(new BalanceUpdatedEvent(balance.Value, incrementSum, response.IsLastReplenishmentAutomatic, response.IsAutoReplenishmentEnabled, isInitialBalanceUpdate));
							}
						}
						catch (ResponseErrorException ex)
						{
							Log.Error(ex, "Ошибка запроса баланса");
							switch (ex.ErrorCode)
							{
							case 100:
								_events.Publish(new LogoutMandatedByServerEvent("Ваш счет заблокирован Оператором системы."));
								break;
							case 1000:
								_events.Publish(new LogoutMandatedByServerEvent("Ваша учетная запись перенесена на новое устройство. Для активации счета на данном устройстве, пройдите регистрацию."));
								break;
							}
						}
					}
					catch (OperationCanceledException)
					{
						if (cancellation.IsCancellationRequested)
						{
							throw;
						}
						Log.Error("Ошибка проверки баланса: нет связи с сервером");
						_notificationManager.HideIcon();
					}
					catch (SignatureKeyIsNullException exception)
					{
						Log.Error(exception, "Ошибка проверки баланса: не найден ключ подписи");
						_events.Publish(new LogoutMandatedByServerEvent("Сессия регистрации истекла. Пожалуйста, выполните повторный вход в учетную запись."));
					}
					catch (Exception exception2)
					{
						Log.Error(exception2, "Ошибка проверки баланса");
						_notificationManager.HideIcon();
					}
				}
				catch (Exception obj2)
				{
					obj = obj2;
				}
				await WaitBetweenIterations();
				Exception obj3 = obj;
				if (obj3 != null)
				{
					ExceptionDispatchInfo.Capture(obj3).Throw();
				}
			}
		}
		catch (OperationCanceledException)
		{
			Log.Debug("Фоновый запрос баланса завершается: отмена");
		}
		catch (Exception exception3)
		{
			Log.Error(exception3, "Ошибка остановки проверки баланса");
		}
		finally
		{
			try
			{
				_notificationManager.HideIcon();
				Log.Debug("Фоновый запрос баланса завершается");
			}
			catch (Exception exception4)
			{
				Log.Error(exception4, "Ошибка прятания нотификации о состоянии сервера");
			}
		}
	}

	private async Task SaveAutoReplenishmentFlagIfNotAlready(bool isAutoReplenishmentEnabled, CancellationToken cancel)
	{
		cancel.ThrowIfCancellationRequested();
		if (!(await _userData.IsAutoReplenishmentEnabled()).HasValue)
		{
			await _userData.SaveAutoReplenishmentEnabled(isAutoReplenishmentEnabled);
			Log.Debug($"Сохранено значение флага автопополнения из запроса баланса: {isAutoReplenishmentEnabled}");
			_events.Publish<AutoReplenishmentFlagFromServerSaved>();
		}
		cancel.ThrowIfCancellationRequested();
	}

	public void RecreateForceNext()
	{
		_forceNext?.Dispose();
		_forceNext = new CancellationTokenSource();
	}

	private async Task WaitBeforeLoop(CancellationToken cancel)
	{
		try
		{
			await _tasking.Delay(TimeSpan.FromSeconds(5.0), _forceNext.Token);
		}
		catch (OperationCanceledException)
		{
			if (cancel.IsCancellationRequested)
			{
				throw;
			}
		}
	}

	private async Task WaitBetweenIterations()
	{
		try
		{
			await _tasking.Delay(IntervalBetweenIterations, _forceNext.Token);
		}
		catch (OperationCanceledException)
		{
			RecreateForceNext();
		}
	}
}
