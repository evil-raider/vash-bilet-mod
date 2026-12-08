using System.Collections.Generic;
using System.Threading.Tasks;
using TransportMobileClient.ViewModels;

namespace TransportMobileClient.Services.BankList;

public interface IBankListLoader
{
	Task<List<BankVM>> Load();
}
