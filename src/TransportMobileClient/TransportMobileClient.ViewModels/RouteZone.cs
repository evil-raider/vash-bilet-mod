namespace TransportMobileClient.ViewModels;

public record RouteZone(RouteStop InStop, RouteStop OutStop, decimal Price, bool IsForwardDirection);
