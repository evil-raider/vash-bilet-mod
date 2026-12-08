using System.Threading.Tasks;

namespace TransportMobileClient.ViewModels;

public interface IBusyVM
{
	bool Yes { get; set; }

	Task Show(string text = null);

	Task Hide();
}
