using System.Threading;
using System.Threading.Tasks;
using TransportMobileClient.Storage;

namespace TransportMobileClient.Services.Workers.TicketSender;

public interface IDirectPaymentSender
{
	Task Invoke(Ticket ticket, int tariffsFileVer, CancellationToken cancel);
}
