using System.Threading.Tasks;

namespace TransportMobileClient.Services.Workers;

public interface IBackgroundServerWorker
{
	void Start();

	Task Stop();

	Task Pause();

	void Resume();
}
