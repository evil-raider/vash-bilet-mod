using System.Collections.Generic;

namespace TransportMobileClient.ViewModels;

public record LoadRegionsResult(List<RegionVM> Regions, RegionVM SelectedRegion);
