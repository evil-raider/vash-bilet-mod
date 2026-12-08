using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TransportMobileClient.Storage;

namespace TransportMobileClient.ViewModels.Main;

public class PassForBuyingSelector : IPassForBuyingSelector
{
	private readonly SqliteRepository _rep;

	private readonly IUserDataStorage _userData;

	private readonly IApp _app;

	public PassForBuyingSelector(SqliteRepository rep, IUserDataStorage userData, IApp app)
	{
		_rep = rep;
		_userData = userData;
		_app = app;
	}

	public async Task<Pass> Invoke(int routeId)
	{
		List<Pass> allowedPasses = PassVersionFilter.Invoke(await _rep.Passes.ByRoute(routeId), _app.VersionName).ToList();
		if (await IsLastPassBuyingWithDelayedActivation())
		{
			Pass pass = allowedPasses.FirstOrDefault((Pass x) => x.IsDelayedActivation);
			if (pass != null)
			{
				return pass;
			}
		}
		return allowedPasses.FirstOrDefault();
	}

	private async Task<bool> IsLastPassBuyingWithDelayedActivation()
	{
		string phoneNumber = await _userData.GetVerifiedPhoneNumber();
		Ticket ticket = await _rep.Tickets.GetLastPassBuying(phoneNumber);
		if (ticket == null)
		{
			return false;
		}
		return (await _rep.Passes.ById(ticket.PassId.GetValueOrDefault()))?.IsDelayedActivation ?? false;
	}
}
