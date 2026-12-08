using System;
using System.Collections.Specialized;
using System.Web;

namespace TransportMobileClient.Services.QRCode;

public class QRCodeParser
{
	public RouteQr Parse(string qrCode)
	{
		NameValueCollection query = HttpUtility.ParseQueryString(new Uri(qrCode).Query);
		int carrierId = ParseRequiredParameterAsInt(query, "c");
		int routeId = ParseRequiredParameterAsInt(query, "m");
		string requiredParameter = GetRequiredParameter(query, "v");
		return new RouteQr(carrierId, routeId, requiredParameter);
	}

	private static int ParseRequiredParameterAsInt(NameValueCollection query, string keyName)
	{
		if (!int.TryParse(GetRequiredParameter(query, keyName), out var result))
		{
			throw new QRCodeParserException("Не удалось разобрать параметр " + keyName + " как число");
		}
		return result;
	}

	private static string GetRequiredParameter(NameValueCollection query, string keyName)
	{
		string text = query.Get(keyName);
		if (string.IsNullOrEmpty(text))
		{
			throw new QRCodeParserException("В QR-коде отсутствует обязательный параметр " + keyName);
		}
		return text.Trim();
	}
}
