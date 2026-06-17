namespace Catering.Mvc.Models
{
    public class GoogleMapsSettings
    {
        public string ApiKey { get; set; } = string.Empty;

        public string DistanceMatrixBaseUrl { get; set; } = "https://maps.googleapis.com/maps/api/distancematrix/json";

        public double DefaultUserLatitude { get; set; } = 39.9208;

        public double DefaultUserLongitude { get; set; } = 32.8541;

        public double NearbyDistanceKm { get; set; } = 20;
    }
}