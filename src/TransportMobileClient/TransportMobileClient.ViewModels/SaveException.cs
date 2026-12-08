using System;

namespace TransportMobileClient.ViewModels;

public class SaveException : Exception
{
	public SaveException(string message)
		: base(message)
	{
	}

	public SaveException(string message, Exception innerException)
		: base(message, innerException)
	{
	}
}
