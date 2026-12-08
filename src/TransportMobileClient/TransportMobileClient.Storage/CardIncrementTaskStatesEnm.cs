using System.ComponentModel;

namespace TransportMobileClient.Storage;

public enum CardIncrementTaskStatesEnm
{
	[Description("Новый")]
	New = 0,
	[Description("В ожидании получения ссылки оплаты")]
	NewWaitForLink = 50,
	[Description("Ожидает оплаты")]
	WaitPayment = 100,
	[Description("Деньги получены")]
	PaymentReceived = 200,
	[Description("Создана задача на фискализацию чека и для отпраки в АСОП")]
	SubTaskCreated = 300,
	[Description("Отправлен в АСОП")]
	PaymentSendToASOP = 1,
	[Description("Платеж отклонен")]
	PaymentDeclined = 2
}
