using System.ComponentModel.DataAnnotations;

namespace Catering.Mvc.Models
{
    public class OrderItemCustomization
    {
        public int Id { get; set; }

        [Required]
        public int OrderItemId { get; set; }

        public OrderItem? OrderItem { get; set; }

        public int CustomizationGroupId { get; set; }

        public int CustomizationOptionId { get; set; }

        [Required]
        [StringLength(100)]
        public string GroupName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string GroupType { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string OptionName { get; set; } = string.Empty;

        [Range(0, 100000)]
        public decimal AdditionalPrice { get; set; }

        [Range(1, 100)]
        public int Quantity { get; set; } = 1;

        public bool IsDeleted { get; set; } = false;

        public DateTime? DeletedAt { get; set; }
    }
}