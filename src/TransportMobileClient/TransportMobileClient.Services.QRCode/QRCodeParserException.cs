using System;
using System.Runtime.Serialization;

namespace TransportMobileClient.Services.QRCode;

[Serializable]
public class QRCodeParserException : Exception
{
	public QRCodeParserException()
	{
	}

	public QRCodeParserException(string message)
		: base(message)
	{
	}

	public QRCodeParserException(string message, Exception inner)
		: base(message, inner)
	{
	}

	protected QRCodeParserException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
