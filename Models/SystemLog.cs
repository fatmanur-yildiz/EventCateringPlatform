using System.ComponentModel.DataAnnotations;

namespace Catering.Mvc.Models
{
    public class SystemLog
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string LogType { get; set; } = string.Empty;

        [Required]
        [StringLength(500)]
        public string Message { get; set; } = string.Empty;

        public string? UserId { get; set; }

        [StringLength(256)]
        public string? UserEmail { get; set; }

        [StringLength(100)]
        public string? RelatedEntityType { get; set; }

        public int? RelatedEntityId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public bool IsDeleted { get; set; } = false;

        public DateTime? DeletedAt { get; set; }
    }
}