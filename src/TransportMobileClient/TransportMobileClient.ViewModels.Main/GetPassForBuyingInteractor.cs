using System.Threading.Tasks;
using NLog;
using TransportMobileClient.Storage;
using TransportMobileClient.Utils;

namespace TransportMobileClient.ViewModels.Main;

public class GetPassForBuyingInteractor
{
	private static readonly ILogger Log = Logs.Get<GetPassForBuyingInteractor>();

	private readonly IPassForBuyingSelector _passForBuyingSelector;

	public GetPassForBuyingInteractor(IPassForBuyingSelector passForBuyingSelector)
	{
		_passForBuyingSelector = passForBuyingSelector;
	}

	public async Task<Pass> Run(int routeId, Ticket lastTicket, bool hasPassForPayment)
	{
		if (hasPassForPayment)
		{
			Log.Debug("Активный проездной есть, покупать НЕ нужно");
			return null;
		}
		Pass pass = await _passForBuyingSelector.Invoke(routeId);
		if (pass == null)
		{
			Log.Debug("НЕТ доступного проездного для покупки");
			return null;
		}
		if (lastTicket == null)
		{
			Log.Debug("Последнего билета не существует, покупать НУЖНО");
			return pass;
		}
		if (lastTicket.IsPassForBuying && lastTicket.PassId == pass.Id)
		{
			if (lastTicket.State == 1)
			{
				Log.Debug($"Последний билет - это одобренный проездной, покупать НЕ нужно | PassId={lastTicket.PassId}");
				return null;
			}
			if (lastTicket.IsProcessing)
			{
				Log.Debug($"Последний билет - это проездной в процессе оформления, покупать НЕ нужно | PassId={lastTicket.PassId}");
				return null;
			}
		}
		Log.Debug("Остальные случаи: покупать НУЖНО");
		return pass;
	}
}
