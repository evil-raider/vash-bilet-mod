using System.Threading.Tasks;

namespace TransportMobileClient.Features.Registration;

public interface IRegistrationInteractor
{
	Task ShowSuccessfulRegistrationMessage(bool oldLitepassUser, int reRegisterTimes);

	Task TryChooseRegion(string phoneNumber);
}
