namespace Catering.Mvc.Models.ViewModels
{
    public class AdminCatererRowViewModel
    {
        public string UserId { get; set; } = string.Empty;

        public string CompanyName { get; set; } = string.Empty;

        public string OwnerName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Phone { get; set; } = string.Empty;

        public string Address { get; set; } = string.Empty;

        public string District { get; set; } = string.Empty;

        public string ServiceArea { get; set; } = string.Empty;

        public double AverageRating { get; set; }

        public int TotalPackages { get; set; }

        public int TotalOrders { get; set; }

        public decimal TotalRevenue { get; set; }

        public string Status { get; set; } = "Active";
    }
}