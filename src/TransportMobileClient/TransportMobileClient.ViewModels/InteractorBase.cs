using System;
using System.Threading.Tasks;

namespace TransportMobileClient.ViewModels;

public class InteractorBase : IInteractorBase
{
	private IBusyVM _busy;

	protected bool IsBusy
	{
		get
		{
			return _busy.Yes;
		}
		set
		{
			_busy.Yes = value;
		}
	}

	public void SetBusyVM(IBusyVM busy)
	{
		_busy = busy;
	}

	protected Task ShowBusy(string text)
	{
		return _busy.Show(text);
	}

	protected Task HideBusy()
	{
		return _busy.Hide();
	}

	protected Task RunBusy(Func<Task> action, Action<Exception> exceptionHandler)
	{
		return _busy.Run(action, exceptionHandler);
	}
}
