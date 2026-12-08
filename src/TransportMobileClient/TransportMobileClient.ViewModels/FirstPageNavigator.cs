using System;
using System.Threading.Tasks;
using NLog;
using Prism.Navigation;
using TransportMobileClient.Storage;
using TransportMobileClient.Utils;

namespace TransportMobileClient.ViewModels;

internal class FirstPageNavigator
{
	private static readonly ILogger Log = Logs.Get<FirstPageNavigator>();

	private readonly INavigationService _navService;

	public FirstPageNavigator(INavigationService navService)
	{
		_navService = navService;
	}

	public Task WhenException(Exception ex)
	{
		NavigationParameters navigationParameters = new NavigationParameters();
		navigationParameters.Add("ErrorText", ex.ToString());
		return _navService.NavigateAsync(NavigationKnown.NavigationRoot("ErrorPage"), navigationParameters);
	}

	public async Task WhenNormal(IUserDataStorage userStorage)
	{
		Exception ex = null;
		try
		{
			INavigationResult navigationResult = await Navigate(userStorage);
			if (navigationResult.Success)
			{
				Log.Debug("First page successfully navigated");
			}
			else
			{
				ex = navigationResult.Exception;
			}
		}
		catch (Exception ex2)
		{
			Log.Fatal(ex2, "Ошибка открытия певого экрана");
			ex = ex2;
		}
		if (ex != null)
		{
			await WhenException(ex);
		}
	}

	private async Task<INavigationResult> Navigate(IUserDataStorage userStorage)
	{
		if (!(await userStorage.HasVerifiedPhoneNumber()))
		{
			return await _navService.NavigateAsync(NavigationKnown.NavigationRoot("TelegramPhoneVerificationPage"));
		}
		return await _navService.NavigateAsync(NavigationKnown.MainRoot("MainPage"));
	}
}
