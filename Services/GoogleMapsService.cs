using System.Globalization;
using System.Text.Json;
using Catering.Mvc.Models;
using Microsoft.Extensions.Options;

namespace Catering.Mvc.Services
{
    public class GoogleMapsService : IGoogleMapsService
    {
        private readonly HttpClient _httpClient;
        private readonly GoogleMapsSettings _settings;

        public GoogleMapsService(
            HttpClient httpClient,
            IOptions<GoogleMapsSettings> settings)
        {
            _httpClient = httpClient;
            _settings = settings.Value;
        }

        public async Task<GoogleDistanceResult> CalculateDistanceAsync(
            double originLatitude,
            double originLongitude,
            double destinationLatitude,
            double destinationLongitude)
        {
            if (string.IsNullOrWhiteSpace(_settings.ApiKey))
            {
                return CalculateApproximateDistance(
                    originLatitude,
                    originLongitude,
                    destinationLatitude,
                    destinationLongitude,
                    "Approximate distance calculated because Google Maps API key is not configured.");
            }

            var url =
                $"{_settings.DistanceMatrixBaseUrl}" +
                $"?units=metric" +
                $"&origins={originLatitude.ToString(CultureInfo.InvariantCulture)},{originLongitude.ToString(CultureInfo.InvariantCulture)}" +
                $"&destinations={destinationLatitude.ToString(CultureInfo.InvariantCulture)},{destinationLongitude.ToString(CultureInfo.InvariantCulture)}" +
                $"&key={_settings.ApiKey}";

            try
            {
                var response = await _httpClient.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                {
                    return CalculateApproximateDistance(
                        originLatitude,
                        originLongitude,
                        destinationLatitude,
                        destinationLongitude,
                        $"Google Maps API request failed. Approximate distance was used. Status code: {response.StatusCode}");
                }

                var json = await response.Content.ReadAsStringAsync();

                using var document = JsonDocument.Parse(json);
                var root = document.RootElement;

                var apiStatus = root.GetProperty("status").GetString();

                if (apiStatus != "OK")
                {
                    return CalculateApproximateDistance(
                        originLatitude,
                        originLongitude,
                        destinationLatitude,
                        destinationLongitude,
                        $"Google Maps API returned status: {apiStatus}. Approximate distance was used.");
                }

                var element = root
                    .GetProperty("rows")[0]
                    .GetProperty("elements")[0];

                var elementStatus = element.GetProperty("status").GetString();

                if (elementStatus != "OK")
                {
                    return CalculateApproximateDistance(
                        originLatitude,
                        originLongitude,
                        destinationLatitude,
                        destinationLongitude,
                        $"Google Maps distance element status: {elementStatus}. Approximate distance was used.");
                }

                var distanceMeters = element.GetProperty("distance").GetProperty("value").GetDouble();
                var durationSeconds = element.GetProperty("duration").GetProperty("value").GetDouble();

                var distanceKm = Math.Round(distanceMeters / 1000.0, 2);
                var durationMinutes = (int)Math.Round(durationSeconds / 60.0);

                return new GoogleDistanceResult
                {
                    IsConfigured = true,
                    IsSuccess = true,
                    StatusMessage = "Distance calculated using Google Maps API.",
                    DistanceKm = distanceKm,
                    DurationMinutes = durationMinutes,
                    IsNearby = distanceKm <= _settings.NearbyDistanceKm
                };
            }
            catch (Exception ex)
            {
                return CalculateApproximateDistance(
                    originLatitude,
                    originLongitude,
                    destinationLatitude,
                    destinationLongitude,
                    $"Google Maps API error: {ex.Message}. Approximate distance was used.");
            }
        }

        private GoogleDistanceResult CalculateApproximateDistance(
            double originLatitude,
            double originLongitude,
            double destinationLatitude,
            double destinationLongitude,
            string message)
        {
            var distanceKm = CalculateHaversineDistanceKm(
                originLatitude,
                originLongitude,
                destinationLatitude,
                destinationLongitude);

            var estimatedDurationMinutes = Math.Max(1, (int)Math.Round(distanceKm / 35.0 * 60.0));

            return new GoogleDistanceResult
            {
                IsConfigured = true,
                IsSuccess = true,
                StatusMessage = message,
                DistanceKm = Math.Round(distanceKm, 2),
                DurationMinutes = estimatedDurationMinutes,
                IsNearby = distanceKm <= _settings.NearbyDistanceKm
            };
        }

        private static double CalculateHaversineDistanceKm(
            double originLatitude,
            double originLongitude,
            double destinationLatitude,
            double destinationLongitude)
        {
            const double earthRadiusKm = 6371.0;

            var latDifference = ToRadians(destinationLatitude - originLatitude);
            var lonDifference = ToRadians(destinationLongitude - originLongitude);

            var originLatRad = ToRadians(originLatitude);
            var destinationLatRad = ToRadians(destinationLatitude);

            var a =
                Math.Sin(latDifference / 2) * Math.Sin(latDifference / 2) +
                Math.Cos(originLatRad) * Math.Cos(destinationLatRad) *
                Math.Sin(lonDifference / 2) * Math.Sin(lonDifference / 2);

            var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

            return earthRadiusKm * c;
        }

        private static double ToRadians(double degrees)
        {
            return degrees * Math.PI / 180.0;
        }
    }
}