namespace TransportMobileClient.Services.QRCode;

public record RouteQr(int CarrierId, int RouteId, string VehicleId, int? VehicleType = null, string LicensePlate = null);
