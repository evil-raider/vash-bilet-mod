namespace TransportMobileClient.Storage;

public enum ReplenishmentStatus
{
	New = 1,
	ProcessedSuccess = 2,
	BankError = 3,
	ExternalSystemError = 4,
	AutoNew = 99,
	AutoSentToBank = 100
}
