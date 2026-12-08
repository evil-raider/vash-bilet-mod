using System.Collections.Generic;

namespace TransportMobileClient.Storage;

public record Tariffs(int Version, IEnumerable<Route> Routes, IEnumerable<Pass> Passes, IEnumerable<PassRouteLink> PassRouteLinks);
