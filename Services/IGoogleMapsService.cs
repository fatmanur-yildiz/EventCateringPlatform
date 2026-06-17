namespace Catering.Mvc.Services
{
    public interface IGoogleMapsService
    {
        Task<GoogleDistanceResult> CalculateDistanceAsync(
            double originLatitude,
            double originLongitude,
            double destinationLatitude,
            double destinationLongitude);
    }
}