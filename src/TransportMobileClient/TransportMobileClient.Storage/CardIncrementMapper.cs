using Server.Client.Models;

namespace TransportMobileClient.Storage;

internal static class CardIncrementMapper
{
	public static CardIncrement ToStorage(this CardIncrementDto r, string phoneNumber)
	{
		return new CardIncrement
		{
			Id = r.Id,
			DateAdded = r.DateCreate,
			DateModification = r.DateModification,
			Amount = (decimal)r.Amount / 100m,
			KindId = r.KindId,
			CardType = r.CardType,
			CardName = r.CardName,
			CardNumber = r.CardNumber,
			QrcId = r.QrcId,
			QrData = r.QrData,
			Status = (CardIncrementTaskStatesEnm)r.Status,
			StatusDesc = r.StatusDesc,
			CheckURL = r.CheckURL,
			PhoneNumber = phoneNumber,
			OrganizationName = r.OrganizationName
		};
	}
}
