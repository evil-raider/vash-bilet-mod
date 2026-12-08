using System.Threading.Tasks;

namespace TransportMobileClient.Services;

public interface IPermissionService
{
	bool IsGranted(PermissionType p);

	bool ShouldShowRequestPermissionRationale(PermissionType p);

	Task<bool> RequestPermissionAsync(PermissionType p);
}
