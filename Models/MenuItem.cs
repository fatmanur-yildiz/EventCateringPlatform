using System.ComponentModel.DataAnnotations;

namespace Catering.Mvc.Models
{
    public class MenuItem
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        // In the new catering system, Price means base price per guest/person.
        [Range(0.01, 100000)]
        public decimal Price { get; set; }

        [Required]
        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        // Event catering fields
        [StringLength(100)]
        public string EventType { get; set; } = "General Event";

        [Range(1, 100000)]
        public int MinimumGuestCount { get; set; } = 50;

        [Range(1, 100000)]
        public int MaximumGuestCount { get; set; } = 1000;

        [StringLength(500)]
        public string ServiceDetails { get; set; } = string.Empty;

        [StringLength(200)]
        public string PackageCategory { get; set; } = "Standard Catering Package";

        // Image fields
        public string ImagePath { get; set; } = string.Empty;

        public string ImageFileName { get; set; } = string.Empty;

        // Caterer relation
        public string UserId { get; set; } = string.Empty;

        public ApplicationUser? User { get; set; }

        // Soft delete fields
        public bool IsDeleted { get; set; } = false;

        public DateTime? DeletedAt { get; set; }

        // Dynamic package options for this catering package
        public ICollection<CustomizationGroup> CustomizationGroups { get; set; } = new List<CustomizationGroup>();
    }
}