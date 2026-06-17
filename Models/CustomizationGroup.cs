using System.ComponentModel.DataAnnotations;

namespace Catering.Mvc.Models
{
    public class CustomizationGroup
    {
        public int Id { get; set; }

        [Required]
        public int MenuItemId { get; set; }

        public MenuItem? MenuItem { get; set; }

        [Required]
        [StringLength(100)]
        public string GroupName { get; set; } = string.Empty;

        // Examples:
        // "Removable", "Addition", "SingleSelect", "MultiSelect"
        [Required]
        [StringLength(50)]
        public string GroupType { get; set; } = string.Empty;

        public bool IsRequired { get; set; }

        public int MinSelection { get; set; } = 0;

        public int MaxSelection { get; set; } = 1;

        // Soft delete fields
        public bool IsDeleted { get; set; } = false;

        public DateTime? DeletedAt { get; set; }

        public ICollection<CustomizationOption> Options { get; set; } = new List<CustomizationOption>();
    }
}