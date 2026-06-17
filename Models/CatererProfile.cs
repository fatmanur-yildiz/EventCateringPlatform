using System.ComponentModel.DataAnnotations;

namespace Catering.Mvc.Models
{
    public class CatererProfile
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        public ApplicationUser? User { get; set; }

        [Required]
        [StringLength(150)]
        public string CompanyName { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string District { get; set; } = string.Empty;

        [Required]
        [StringLength(300)]
        public string Address { get; set; } = string.Empty;

        // Google Maps location values
        public double Latitude { get; set; }

        public double Longitude { get; set; }

        [StringLength(30)]
        public string PhoneNumber { get; set; } = string.Empty;

        [StringLength(256)]
        public string ContactEmail { get; set; } = string.Empty;

        [StringLength(700)]
        public string Description { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime? UpdatedAt { get; set; }

        public bool IsDeleted { get; set; } = false;

        public DateTime? DeletedAt { get; set; }
    }
}