using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TransportMobileClient.Storage;

namespace TransportMobileClient.ViewModels.Main;

public class GetPassForPaymentInteractor : IGetPassForPaymentInteractor
{
	private readonly IUserDataStorage _userData;

	private readonly SqliteRepository _rep;

	public GetPassForPaymentInteractor(IUserDataStorage userData, SqliteRepository rep)
	{
		_userData = userData;
		_rep = rep;
	}

	public Task<PassForPaymentSearchResult> Run(int routeId)
	{
		return Task.Run(async () =>
		{
			List<Pass> allRoutePasses = await _rep.Passes.ByRoute(routeId);
			if (allRoutePasses.Count == 0)
			{
				return (PassForPaymentSearchResult)null;
			}
			string phoneNumber = await _userData.GetVerifiedPhoneNumber();
			GetPassesForPayment.PassesForPayment passesForPayment = GetPassesForPayment.Run(await _rep.ActivePasses.ByPhone(phoneNumber), allRoutePasses, DateTime.Now);
			if (passesForPayment.DelayedActivationPassCount > 0 && passesForPayment.ByCountPassCount > 0 && passesForPayment.ActivatedPass == null)
			{
				return new PassForPaymentSearchResult(null, 2);
			}
			PassForPayment passForPayment = ChoosePass(passesForPayment);
			return (passForPayment == null) ? null : new PassForPaymentSearchResult(passForPayment, 0);
		});
	}

	private static PassForPayment ChoosePass(GetPassesForPayment.PassesForPayment passesForPayment)
	{
		if (passesForPayment.ActivatedPass != null)
		{
			return passesForPayment.ActivatedPass;
		}
		List<PassForPayment> passes = passesForPayment.Passes;
		PassForPayment passForPayment = (from x in passes
			where x.Pass.IsByDate
			orderby x.ActivePass.EndDateTime descending
			select x).FirstOrDefault();
		if (passForPayment != null)
		{
			return passForPayment;
		}
		return (from x in passes
			where x.Pass.IsByCount
			orderby x.ActivePass.LastStatusDateTime
			select x).FirstOrDefault();
	}
}
