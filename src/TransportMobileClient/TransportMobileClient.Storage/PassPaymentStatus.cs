namespace TransportMobileClient.Storage;

public enum PassPaymentStatus
{
	New = 1,
	ProcessedSuccess,
	BankError,
	AccountSystemError
}
