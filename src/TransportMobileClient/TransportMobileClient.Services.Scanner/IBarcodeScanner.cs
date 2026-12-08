using System.Threading.Tasks;

namespace TransportMobileClient.Services.Scanner;

public interface IBarcodeScanner
{
	Task<string> ScanQR();
}
