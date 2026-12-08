using TransportMobileClient.Services.QRCode;
using TransportMobileClient.Storage;

namespace TransportMobileClient.ViewModels;

public record RouteState(Route Route, RouteQr RouteQr, RouteZone Zone);
