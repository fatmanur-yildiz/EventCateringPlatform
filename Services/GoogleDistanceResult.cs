namespace Catering.Mvc.Services
{
    public class GoogleDistanceResult
    {
        public bool IsConfigured { get; set; }

        public bool IsSuccess { get; set; }

        public string StatusMessage { get; set; } = string.Empty;

        public double? DistanceKm { get; set; }

        public int? DurationMinutes { get; set; }

        public bool IsNearby { get; set; }
    }
}