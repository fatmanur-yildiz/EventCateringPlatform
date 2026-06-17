namespace Catering.Mvc.Models.ViewModels
{
    public class AdminAccountRowViewModel
    {
        public string Id { get; set; } = string.Empty;

        public string FullName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

        public string Address { get; set; } = "-";

        public string District { get; set; } = "-";

        public string RegisterDate { get; set; } = "-";

        public string Role { get; set; } = string.Empty;

        public int TotalOrders { get; set; }

        public decimal TotalSpent { get; set; }

        public string AccountStatus { get; set; } = "Active";

        public string PasswordMask { get; set; } = "********";
    }
}
