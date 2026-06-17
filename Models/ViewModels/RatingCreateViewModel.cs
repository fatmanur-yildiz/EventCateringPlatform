using System.ComponentModel.DataAnnotations;

namespace Catering.Mvc.Models.ViewModels
{
    public class RatingCreateViewModel
    {
        public int OrderId { get; set; }

        public int OrderItemId { get; set; }

        public int MenuItemId { get; set; }

        public string CatererUserId { get; set; } = string.Empty;

        public string PackageName { get; set; } = string.Empty;

        public string CatererName { get; set; } = string.Empty;

        public int GuestCount { get; set; }

        public decimal OrderTotal { get; set; }

        [Range(1, 5, ErrorMessage = "Please select a package rating.")]
        public int MenuItemScore { get; set; } = 0;

        [StringLength(700)]
        public string MenuItemComment { get; set; } = string.Empty;

        [Range(1, 5, ErrorMessage = "Please select a caterer rating.")]
        public int CatererScore { get; set; } = 0;

        [StringLength(700)]
        public string CatererComment { get; set; } = string.Empty;
    }
}