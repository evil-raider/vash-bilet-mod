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

	private readonly AutoUseSettingsService _autoUseSettings;

	public GetPassForPaymentInteractor(IUserDataStorage userData, SqliteRepository rep, AutoUseSettingsService autoUseSettings)
	{
		_userData = userData;
		_rep = rep;
		_autoUseSettings = autoUseSettings;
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
			List<AutoUsePriorityItem> priorityItems = await _autoUseSettings.GetAllItemsAsync();
			PassForPayment prioritizedPass = ChooseByUserPriority(passesForPayment, priorityItems);
			if (prioritizedPass != null)
			{
				return new PassForPaymentSearchResult(prioritizedPass, 0);
			}
			if (passesForPayment.DelayedActivationPassCount > 0 && passesForPayment.ByCountPassCount > 0 && passesForPayment.ActivatedPass == null)
			{
				return new PassForPaymentSearchResult(null, 2);
			}
			PassForPayment passForPayment = ChoosePass(passesForPayment);
			return (passForPayment == null) ? null : new PassForPaymentSearchResult(passForPayment, 0);
		});
	}

	private static PassForPayment ChooseByUserPriority(GetPassesForPayment.PassesForPayment passesForPayment, List<AutoUsePriorityItem> priorityItems)
	{
		if (passesForPayment.Passes == null || passesForPayment.Passes.Count == 0 || priorityItems == null)
		{
			return null;
		}
		foreach (AutoUsePriorityItem item in priorityItems)
		{
			if (!item.IsEnabled || item.Id <= 0)
			{
				continue;
			}
			List<PassForPayment> matches = passesForPayment.Passes.Where((PassForPayment x) => x.Pass.Id == item.Id).ToList();
			if (matches.Count > 0)
			{
				return matches.FirstOrDefault((PassForPayment x) => x.Pass.IsDelayedActivation && x.ActivePass.EndDateTime.HasValue)
					?? (from x in matches where x.Pass.IsByDate orderby x.ActivePass.EndDateTime descending select x).FirstOrDefault()
					?? (from x in matches orderby x.ActivePass.LastStatusDateTime select x).First();
			}
		}
		return null;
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
