using System.ComponentModel.DataAnnotations;

namespace Catering.Mvc.Models
{
    public class OrderItem
    {
        public int Id { get; set; }

        [Required]
        public int OrderId { get; set; }

        public Order? Order { get; set; }

        [Required]
        public int MenuItemId { get; set; }

        public MenuItem? MenuItem { get; set; }

        // Snapshot fields
        // Menü sonradan değişse bile sipariş anındaki bilgi burada saklanır.
        [Required]
        [StringLength(100)]
        public string MenuItemName { get; set; } = string.Empty;

        public string MenuItemImagePath { get; set; } = string.Empty;

        [Range(0, 100000)]
        public decimal BasePrice { get; set; }

        [Range(1, 100)]
        public int Quantity { get; set; }

        [Range(0, 100000)]
        public decimal UnitTotal { get; set; }

        [Range(0, 1000000)]
        public decimal LineTotal { get; set; }

        // Soft delete fields
        public bool IsDeleted { get; set; } = false;

        public DateTime? DeletedAt { get; set; }

        public ICollection<OrderItemCustomization> SelectedCustomizations { get; set; } = new List<OrderItemCustomization>();
    }
}