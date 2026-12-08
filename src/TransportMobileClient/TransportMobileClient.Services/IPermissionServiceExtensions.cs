using System.Threading.Tasks;

namespace TransportMobileClient.Services;

public static class IPermissionServiceExtensions
{
	public static Task<bool> RequestPermissionIfNeededAsync(this IPermissionService service, PermissionType p)
	{
		if (!service.IsGranted(PermissionType.ReceiveSms))
		{
			return service.RequestPermissionAsync(PermissionType.ReceiveSms);
		}
		return Task.FromResult(result: true);
	}
}
