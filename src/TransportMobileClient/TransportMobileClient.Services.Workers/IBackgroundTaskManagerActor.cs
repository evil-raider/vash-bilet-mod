namespace TransportMobileClient.Services.Workers;

public interface IBackgroundTaskManagerActor
{
	void Start();

	void Stop();

	void Pause();

	void Resume();
}
