namespace Catering.Mvc.Models.ViewModels
{
    public class NearbyPackageViewModel
    {
        public int MenuItemId { get; set; }

        public string PackageName { get; set; } = string.Empty;

        public string EventType { get; set; } = string.Empty;

        public string PackageCategory { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string ImagePath { get; set; } = string.Empty;

        public decimal PricePerGuest { get; set; }

        public int MinimumGuestCount { get; set; }

        public int MaximumGuestCount { get; set; }

        public string CatererName { get; set; } = string.Empty;

        public string CatererDistrict { get; set; } = string.Empty;

        public string CatererAddress { get; set; } = string.Empty;

        public string CatererContactEmail { get; set; } = string.Empty;

        public string CatererPhoneNumber { get; set; } = string.Empty;

        public double CatererLatitude { get; set; }

        public double CatererLongitude { get; set; }

        public double? DistanceKm { get; set; }

        public int? DurationMinutes { get; set; }

        public bool IsNearby { get; set; }

        public string GoogleMapsStatusMessage { get; set; } = string.Empty;
    }
}