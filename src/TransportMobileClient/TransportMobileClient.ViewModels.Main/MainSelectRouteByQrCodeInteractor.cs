using System;
using System.Runtime.ExceptionServices;
using System.Threading.Tasks;
using NLog;
using Server.Client;
using Server.Client.Models;
using Server.Client.Models.Data;
using TransportMobileClient.Services;
using TransportMobileClient.Services.QRCode;
using TransportMobileClient.Services.Scanner;
using TransportMobileClient.Storage;
using TransportMobileClient.Utils;

namespace TransportMobileClient.ViewModels.Main;

public class MainSelectRouteByQrCodeInteractor : InteractorBase
{
	private class TariffsNotFoundException : Exception
	{
	}

	private class QrCodeScanningException : Exception
	{
		public bool EmptyQrCodeScanned { get; }

		public QrCodeScanningException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

		public QrCodeScanningException(bool emptyQrCodeScanned)
		{
			EmptyQrCodeScanned = emptyQrCodeScanned;
		}
	}

	private class QrCodeParsingFailedException : Exception
	{
		public QrCodeParsingFailedException(string message, Exception innerException)
			: base(message, innerException)
		{
		}
	}

	private class ServerQrCodeParsingFailedException : Exception
	{
		public ServerQrCodeParsingFailedException(string message, Exception innerException)
			: base(message, innerException)
		{
		}
	}

	private class RouteNotFoundByScannedQrCodeException : Exception
	{
	}

	private class ZoneRouteUnsupportedException : Exception
	{
	}

	private static readonly ILogger Log = Logs.Get<MainSelectRouteByQrCodeInteractor>();

	private readonly SqliteRepository _rep;

	private readonly IAppDialogService _dialogs;

	private readonly IBarcodeScanner _barcodeScanner;

	private readonly SaveSelectedRouteRegionIdIfNew _saveSelectedRouteRegionIdIfNew;

	private readonly IServerClient _server;

	private readonly IUserDataStorage _userData;

	private readonly IDevice _device;

	private readonly ISoundService _sound;

	private bool _miniScanProcessing;

	public event Func<Task> ShowNoTariffsErrorRequested;

	public event Func<RouteState, Task> SetRouteStateRequested;

	public event Action ValidQrDetectedForMiniScanner;

	public event Func<Task> MiniScannerResumeIfNoRouteRequested;

	public event Action PrepareAutoUseRequested;

	public event Action<string> MiniScannerErrorNotice;

	public event Action MiniScannerClearNotice;

	public MainSelectRouteByQrCodeInteractor(SqliteRepository rep, IAppDialogService dialogs, IBarcodeScanner barcodeScanner, SaveSelectedRouteRegionIdIfNew saveSelectedRouteRegionIdIfNew, IServerClient server, IUserDataStorage userData, IDevice device, ISoundService sound)
	{
		_rep = rep;
		_dialogs = dialogs;
		_barcodeScanner = barcodeScanner;
		_saveSelectedRouteRegionIdIfNew = saveSelectedRouteRegionIdIfNew;
		_server = server;
		_userData = userData;
		_device = device;
		_sound = sound;
	}

	public async Task Run()
	{
		if (IsBusy)
		{
			return;
		}
		Exception obj = null;
		try
		{
			try
			{
				if (_device.IsAndroidPlatform)
				{
					await ShowBusy("Сканировение QR-кода маршрута");
				}
				await CheckIfTariffsLoaded();
				(RouteQr, Route) tuple = await ParseRouteQr(await ScanRouteQr());
				RouteQr item = tuple.Item1;
				Route newRoute = tuple.Item2;
				RouteState arg = new RouteState(newRoute, item, null);
				PrepareAutoUseRequested?.Invoke();
				await SetRouteStateRequested(arg);
				await _saveSelectedRouteRegionIdIfNew.Run(newRoute.RegionId);
			}
			catch (Exception e)
			{
				await HandleException(e);
			}
		}
		catch (Exception obj2)
		{
			obj = obj2;
		}
		await HideBusy();
		Exception obj3 = obj;
		if (obj3 != null)
		{
			ExceptionDispatchInfo.Capture(obj3).Throw();
		}
	}

	public async Task RunFromMiniScanner(string rawQr)
	{
		if (IsBusy || _miniScanProcessing || string.IsNullOrWhiteSpace(rawQr))
		{
			return;
		}
		_miniScanProcessing = true;
		bool routeSet = false;
		try
		{
			Log.Debug("MiniScanner QR-code: " + rawQr);
			if (await _rep.KeyValues.GetTariffsVersion() == -1)
			{
				Log.Debug("MiniScanner ignored QR: tariffs not loaded yet");
				MiniScannerErrorNotice?.Invoke("Тарифы ещё не загружены");
				return;
			}

			RouteQr routeQr;
			Route route;

			if (!IsSbpQr(rawQr))
			{
				try
				{
					routeQr = ParseQrWithParams(rawQr);
					route = await _rep.Routes.Get(new RouteIdentity(routeQr.CarrierId, routeQr.RouteId));
				}
				catch (Exception ex)
				{
					Log.Debug($"MiniScanner ignored non-route QR: {ex.Message}");
					MiniScannerErrorNotice?.Invoke("Это не QR-код маршрута");
					return;
				}
				if (route == null || route.Type == RouteTypes.Zone)
				{
					Log.Debug("MiniScanner ignored QR: route not found or zone route unsupported");
					MiniScannerErrorNotice?.Invoke("Маршрут не найден");
					return;
				}
				MiniScannerClearNotice?.Invoke();
				ValidQrDetectedForMiniScanner?.Invoke();
				try { await _sound.Beep(); } catch { }
			}
			else
			{
				ValidQrDetectedForMiniScanner?.Invoke();
				(RouteQr, Route) tuple = await ParseRouteQr(rawQr);
				routeQr = tuple.Item1;
				route = tuple.Item2;
				MiniScannerClearNotice?.Invoke();
				try { await _sound.Beep(); } catch { }
			}

			routeSet = true;
			RouteState arg = new RouteState(route, routeQr, null);
			PrepareAutoUseRequested?.Invoke();
			await SetRouteStateRequested(arg);
			await _saveSelectedRouteRegionIdIfNew.Run(route.RegionId);
		}
		catch (Exception e)
		{
			Log.Error(e, "MiniScanner error");
			if (e is TariffsNotFoundException)
			{
				MiniScannerErrorNotice?.Invoke("Тарифы ещё не загружены");
			}
			else if (e is ServerQrCodeParsingFailedException)
			{
				MiniScannerErrorNotice?.Invoke(string.IsNullOrWhiteSpace(e.Message) ? "Ошибка сервера" : e.Message);
			}
			else
			{
				MiniScannerErrorNotice?.Invoke("Маршрут не найден");
			}
		}
		finally
		{
			await HideBusy();
			_miniScanProcessing = false;
			if (!routeSet && MiniScannerResumeIfNoRouteRequested != null)
			{
				await MiniScannerResumeIfNoRouteRequested();
			}
		}
	}

	private async Task CheckIfTariffsLoaded()
	{
		if (await _rep.KeyValues.GetTariffsVersion() == -1)
		{
			throw new TariffsNotFoundException();
		}
	}

	private async Task<string> ScanRouteQr()
	{
		string text;
		try
		{
			text = await _barcodeScanner.ScanQR();
		}
		catch (Exception innerException)
		{
			throw new QrCodeScanningException("QR-code scanning failed", innerException);
		}
		Log.Debug("QR-code: " + text);
		if (text.IsNullOrEmpty())
		{
			throw new QrCodeScanningException(emptyQrCodeScanned: true);
		}
		return text;
	}

	private async Task<(RouteQr newQr, Route newRoute)> ParseRouteQr(string routeQr)
	{
		_ = 1;
		RouteQr newQr;
		Route route;
		try
		{
			newQr = await ParseQr(routeQr);
			route = await _rep.Routes.Get(new RouteIdentity(newQr.CarrierId, newQr.RouteId));
		}
		catch (Exception ex) when (!(ex is ServerQrCodeParsingFailedException))
		{
			throw new QrCodeParsingFailedException("QR-code parsing failed", ex);
		}
		if (route == null)
		{
			throw new RouteNotFoundByScannedQrCodeException();
		}
		if (route.Type == RouteTypes.Zone)
		{
			throw new ZoneRouteUnsupportedException();
		}
		return (newQr: newQr, newRoute: route);
	}

	private async Task<RouteQr> ParseQr(string routeQr)
	{
		if (IsSbpQr(routeQr))
		{
			return await ParseQrByServer(routeQr);
		}
		return ParseQrWithParams(routeQr);
	}

	private bool IsSbpQr(string routeQr)
	{
		if (!routeQr.StartsWith("https://qr.nspk.ru"))
		{
			return routeQr.StartsWith("https://qr.bilet.nspk.ru");
		}
		return true;
	}

	private async Task<RouteQr> ParseQrByServer(string routeQr)
	{
		string phoneNumber = await _userData.GetVerifiedPhoneNumber();
		int tariffsFileVer = await _rep.KeyValues.GetTariffsVersion();
		try
		{
			await ShowBusy("Поиск маршрута на сервере");
			GetSbpLinkInfoResponse getSbpLinkInfoResponse = await _server.GetSbpLinkInfo(new GetSbpLinkInfoRequest
			{
				Link = routeQr,
				PhoneNumber = phoneNumber,
				TariffsFileVersion = tariffsFileVer,
				DeviceTime = DateTimeOffset.Now
			});
			return new RouteQr(getSbpLinkInfoResponse.CarrierNeroId, getSbpLinkInfoResponse.SubRouteId ?? getSbpLinkInfoResponse.RouteId, getSbpLinkInfoResponse.VehicleNumber);
		}
		catch (ResponseErrorException ex)
		{
			throw new ServerQrCodeParsingFailedException(ex.Message, ex);
		}
		catch (Exception innerException)
		{
			throw new ServerQrCodeParsingFailedException("Нет связи с сервером", innerException);
		}
	}

	private static RouteQr ParseQrWithParams(string routeQr)
	{
		return new QRCodeParser().Parse(routeQr);
	}

	private async Task HandleException(Exception e)
	{
		if (!(e is TariffsNotFoundException))
		{
			if (!(e is QrCodeScanningException ex))
			{
				if (!(e is QrCodeParsingFailedException))
				{
					if (!(e is RouteNotFoundByScannedQrCodeException))
					{
						if (!(e is ZoneRouteUnsupportedException))
						{
							if (e is ServerQrCodeParsingFailedException)
							{
								Log.Error(e, "Server error");
								await _dialogs.ShowError(e.Message);
							}
							else
							{
								Log.Error(e, "Ошибка выбора маршрута по qr-коду");
							}
						}
						else
						{
							Log.Error("Zone route unsupported!");
							await _dialogs.ShowError("Маршрут не найден");
						}
					}
					else
					{
						Log.Error("Route not found by scanned qr-code");
						await _dialogs.ShowError("Маршрут не найден");
					}
				}
				else
				{
					Log.Error(e);
					await _dialogs.ShowError("Маршрут не найден");
				}
			}
			else if (ex.EmptyQrCodeScanned)
			{
				Log.Error("Empty qr-code scanned: ignored");
			}
			else
			{
				Log.Error(ex);
				await _dialogs.ShowError("Ошибка сканирования QR-кода");
			}
		}
		else if (ShowNoTariffsErrorRequested != null)
		{
			await ShowNoTariffsErrorRequested();
		}
	}
}
