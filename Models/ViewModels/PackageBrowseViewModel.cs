namespace Catering.Mvc.Models.ViewModels
{
    public class PackageBrowseViewModel
    {
        public List<NearbyPackageViewModel> Packages { get; set; } = new List<NearbyPackageViewModel>();

        public string? Search { get; set; }

        public string? District { get; set; }

        public string? EventType { get; set; }

        public double UserLatitude { get; set; }

        public double UserLongitude { get; set; }

        public bool IsGoogleMapsConfigured { get; set; }

        public bool ShowAllPackages { get; set; }

        public bool IsLocationProvided { get; set; }

        public string GoogleMapsMessage { get; set; } = string.Empty;
    }
}