using System;
using Xamarin.Forms;

namespace TransportMobileClient.Utils;

internal class MyTimerFactory : IMyTimerFactory
{
	public IMyTimer InBackground(Action callback)
	{
		return new MyTimer(callback);
	}

	public IMyTimer InUi(Action callback)
	{
		return new MyTimer(() =>
		{
			Device.BeginInvokeOnMainThread(callback);
		});
	}
}
