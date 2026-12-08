using System;
using System.Threading.Tasks;
using NLog;
using TransportMobileClient.Domain;
using TransportMobileClient.Utils;

namespace TransportMobileClient.ViewModels;

public class OpenSbpUrl
{
	private static readonly ILogger Log = Logs.Get<OpenSbpUrl>();

	private readonly ILauncher _launcher;

	private readonly SbpUrlBankQualifier _spbUrlBankQualifier;

	public OpenSbpUrl(ILauncher launcher, SbpUrlBankQualifier spbUrlBankQualifier)
	{
		_launcher = launcher;
		_spbUrlBankQualifier = spbUrlBankQualifier;
	}

	public async Task Invoke(string url)
	{
		string text = await _spbUrlBankQualifier.Invoke(url);
		if (text != url)
		{
			Log.Debug("Прямая ссылка для открытия сразу в приложении банка: " + text);
		}
		try
		{
			await _launcher.OpenAsync(text);
			Log.Debug("Прямая ссылка успешно открыта");
		}
		catch (Exception exception)
		{
			Log.Error(exception, "Не удалось открыть прямую ссылку, поэтому открываем универсальную");
			await _launcher.OpenAsync(url);
		}
	}
}
