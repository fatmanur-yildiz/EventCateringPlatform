using System.ComponentModel.DataAnnotations;

namespace Catering.Mvc.Models
{
    public class Order
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        public ApplicationUser? User { get; set; }

        [Range(0, 1000000)]
        public decimal TotalPrice { get; set; }

        [Required]
        [StringLength(50)]
        public string Status { get; set; } = "Completed";

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Agreement approval fields
        public bool AgreementAccepted { get; set; } = false;

        public DateTime? AgreementAcceptedAt { get; set; }

        [StringLength(100)]
        public string AgreementApprovalCode { get; set; } = string.Empty;

        // Soft delete fields
        public bool IsDeleted { get; set; } = false;

        public DateTime? DeletedAt { get; set; }

        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}