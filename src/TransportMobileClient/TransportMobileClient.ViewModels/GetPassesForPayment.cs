using System;
using System.Collections.Generic;
using System.Linq;
using TransportMobileClient.Storage;

namespace TransportMobileClient.ViewModels;

internal static class GetPassesForPayment
{
	public record PassesForPayment(List<PassForPayment> Passes, int DelayedActivationPassCount, int ByCountPassCount, PassForPayment ActivatedPass);

	public static PassesForPayment Run(List<ActivePass> allActivePasses, List<Pass> allRoutePasses, DateTime now)
	{
		List<PassForPayment> list = new List<PassForPayment>();
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		PassForPayment passForPayment = null;
		foreach (ActivePass activePass in allActivePasses)
		{
			Pass pass = allRoutePasses.FirstOrDefault((Pass x) => x.Id == activePass.LongTicketTypeId);
			if (!(pass != null))
			{
				continue;
			}
			bool flag = true;
			if (pass.IsByDate)
			{
				flag = activePass.EndDateTime.HasValue && activePass.EndDateTime?.ToLocalTime() > now;
			}
			bool flag2 = true;
			if (pass.IsByCount)
			{
				flag2 = activePass.RemainingTravelCount > 0;
			}
			if (!(flag & flag2))
			{
				continue;
			}
			PassForPayment passForPayment2 = new PassForPayment(pass, activePass);
			if (pass.IsDelayedActivation)
			{
				num++;
				if (passForPayment2.ActivePass.EndDateTime.HasValue)
				{
					passForPayment = passForPayment2;
					num3++;
				}
			}
			else if (pass.IsByCount)
			{
				num2++;
			}
			list.Add(passForPayment2);
		}
		return new PassesForPayment(list, num, num2, (num3 == 1) ? passForPayment : null);
	}
}
