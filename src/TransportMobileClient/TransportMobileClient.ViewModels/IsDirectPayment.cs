using NLog;
using TransportMobileClient.Storage;
using TransportMobileClient.Utils;

namespace TransportMobileClient.ViewModels;

public static class IsDirectPayment
{
	private static readonly ILogger Log = Logs.Get(typeof(IsDirectPayment));

	public static bool ForRoutePayment(Route route, RouteZone zone, bool noPassForPayment, decimal balance)
	{
		bool flag = zone != null;
		decimal num = (flag ? zone.Price : route.Price);
		bool flag2 = noPassForPayment && (balance < num || route.PayBySbp);
		Log.Debug($"ForRoutePayment(): result={flag2} noPassForPayment={noPassForPayment} balance={balance} routeId={route.RouteId} isZonalRoute={flag} routePrice={num} routePayBySbp={route.PayBySbp}");
		return flag2;
	}

	public static bool ForPassBuying(Pass pass, decimal balance)
	{
		bool flag = balance < pass.Price || pass.PayBySbp;
		Log.Debug($"ForPassBuying(): {flag} balance={balance} pass.Id={pass.Id} pass.Price={pass.Price} pass.PayBySbp={pass.PayBySbp}");
		return flag;
	}
}
