using System.ComponentModel.DataAnnotations;

namespace Catering.Mvc.Models
{
    public class CustomizationOption
    {
        public int Id { get; set; }

        [Required]
        public int CustomizationGroupId { get; set; }

        public CustomizationGroup? CustomizationGroup { get; set; }

        [Required]
        [StringLength(100)]
        public string OptionName { get; set; } = string.Empty;

        [Range(0, 100000)]
        public decimal AdditionalPrice { get; set; } = 0;

        public bool IsDefaultSelected { get; set; } = false;

        // Soft delete fields
        public bool IsDeleted { get; set; } = false;

        public DateTime? DeletedAt { get; set; }
    }
}