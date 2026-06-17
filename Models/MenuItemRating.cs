using System.ComponentModel.DataAnnotations;

namespace Catering.Mvc.Models
{
    public class MenuItemRating
    {
        public int Id { get; set; }

        [Required]
        public int OrderId { get; set; }

        public Order? Order { get; set; }

        [Required]
        public int OrderItemId { get; set; }

        public OrderItem? OrderItem { get; set; }

        [Required]
        public int MenuItemId { get; set; }

        public MenuItem? MenuItem { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        public ApplicationUser? User { get; set; }

        [Range(1, 5)]
        public int Score { get; set; }

        [StringLength(700)]
        public string Comment { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public bool IsDeleted { get; set; } = false;

        public DateTime? DeletedAt { get; set; }
    }
}