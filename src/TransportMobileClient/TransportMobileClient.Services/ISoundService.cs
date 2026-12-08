using System.Threading.Tasks;

namespace TransportMobileClient.Services;

public interface ISoundService
{
	Task Beep();

	void TicketVerified();
}
