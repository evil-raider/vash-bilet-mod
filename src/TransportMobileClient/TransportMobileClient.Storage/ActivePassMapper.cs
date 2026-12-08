using Server.Client.Models;

namespace TransportMobileClient.Storage;

internal static class ActivePassMapper
{
	public static ActivePass ToStorage(this LongTicket t, string phoneNumber)
	{
		return new ActivePass
		{
			Id = t.Id,
			DateAdded = t.DateAdded,
			LongTicketTypeId = t.LongTicketTypeId,
			LongTicketTypeName = t.LongTicketTypeName,
			LastStatusDateTime = t.LastStatusDateTime,
			ClientDeviceId = t.ClientDeviceId,
			PhoneNumber = phoneNumber,
			Serial = t.Serial,
			Number = t.Number,
			PurchasePrice = t.PurchasePrice,
			RemainingTravelCount = t.RemainingTravelCount,
			MaxTravelCount = t.MaxTravelCount,
			EndDateTime = t.EndDateTime,
			DateFirstUse = t.DateFirstUse,
			DateLastUse = t.DateLastUse,
			Status = t.Status.ToStorage(),
			ExternalSystemTransactionId = t.ExternalSystemTransactionId,
			CheckURL = t.CheckURL,
			CheckStatus = t.CheckStatus,
			FiscalCheckId = t.FiscalCheckId,
			FiscalCheckIdString = t.FiscalCheckIdString,
			FiscalizationDate = t.FiscalizationDate
		};
	}

	public static PassPaymentStatus ToStorage(this LongTicketPaymentStatus s)
	{
		return (PassPaymentStatus)s;
	}
}
