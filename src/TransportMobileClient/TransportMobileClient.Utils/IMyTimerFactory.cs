using System;

namespace TransportMobileClient.Utils;

public interface IMyTimerFactory
{
	IMyTimer InBackground(Action callback);

	IMyTimer InUi(Action callback);
}
