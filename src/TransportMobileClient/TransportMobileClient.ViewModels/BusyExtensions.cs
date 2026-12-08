using System;
using System.Threading.Tasks;

namespace TransportMobileClient.ViewModels;

internal static class BusyExtensions
{
	public static async Task Run(this IBusyVM busy, Func<Task> action, Action<Exception> exceptionHandler)
	{
		if (busy.Yes)
		{
			return;
		}
		try
		{
			busy.Yes = true;
			await action();
		}
		catch (Exception obj)
		{
			exceptionHandler(obj);
		}
		finally
		{
			busy.Yes = false;
		}
	}
}
