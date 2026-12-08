using System;
using System.Threading.Tasks;
using TransportMobileClient.Storage;

namespace TransportMobileClient.ViewModels;

public class GetActivePassWithOverlappingDatesInteractor : InteractorBase, IGetActivePassWithOverlappingDatesInteractor, IInteractorBase
{
	private readonly SqliteRepository _rep;

	public GetActivePassWithOverlappingDatesInteractor(SqliteRepository rep)
	{
		_rep = rep;
	}

	public async Task<ActivePass> Run(DateTimeOffset rowStartDate, DateTimeOffset? rowEndDate)
	{
		if (!rowEndDate.HasValue)
		{
			return null;
		}
		return await _rep.ActivePasses.GetOverlappingPassOrNull(rowStartDate, rowEndDate.Value);
	}
}
