using System.Threading.Tasks;

namespace TransportMobileClient.Services.Support;

public interface ILogsReader
{
	Task<byte[]> ReadZipped();
}
