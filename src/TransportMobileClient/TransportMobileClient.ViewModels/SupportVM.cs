using System;
using System.Threading.Tasks;
using System.Windows.Input;
using NLog;
using TransportMobileClient.Utils;

namespace TransportMobileClient.ViewModels;

public class SupportVM : ViewModelBase
{
	private static readonly ILogger Log = Logs.Get<SupportVM>();

	private readonly ILauncher _launcher;

	public ICommand ShowAboutProblemCmd => new DelegateCommandAsync(ShowAboutProblem);

	public ICommand OpenTelegramChannelCmd => new DelegateCommandAsync(OpenTelegramChannel);

	public SupportVM(CommonServices commonServices, ILauncher launcher)
		: base(commonServices)
	{
		_launcher = launcher;
	}

	private Task ShowAboutProblem()
	{
		return Busy.Run(Navigation.ShowAboutProblem, (Exception ex) =>
		{
			Log.Error(ex, "Ошибка показа экрана 'Сообщить о проблеме'");
		});
	}

	private Task OpenTelegramChannel()
	{
		return Busy.Run(async () =>
		{
			await _launcher.OpenAsync("https://t.me/vashbilet");
			await Navigation.ShowMain(showChooseRegion: false);
		}, (Exception ex) =>
		{
			Log.Error(ex, "Ошибка открытия ссылки телеграм-канала");
		});
	}
}
