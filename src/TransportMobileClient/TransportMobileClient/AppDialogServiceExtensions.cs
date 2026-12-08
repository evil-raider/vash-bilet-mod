using System.Threading.Tasks;
using NLog;

namespace TransportMobileClient;

internal static class AppDialogServiceExtensions
{
	public const string TARIFFS_NOT_LOADED_ERROR = "Данные о маршрутах не загружены. Необходимо соединение с Интернет для автоматической загрузки данных.";

	public static async Task ShowNoTariffsError(this IAppDialogService dialogs, ILogger log)
	{
		log.Error("No tariffs found");
		await dialogs.ShowError("Данные о маршрутах не загружены. Необходимо соединение с Интернет для автоматической загрузки данных.");
	}
}
