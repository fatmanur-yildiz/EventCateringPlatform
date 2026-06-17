using System.ComponentModel.DataAnnotations;

namespace Catering.Mvc.Models.ViewModels
{
    public class PaymentViewModel
    {
        [Required(ErrorMessage = "Card holder name is required.")]
        [StringLength(100)]
        public string CardHolderName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Card number is required.")]
        [StringLength(19, MinimumLength = 16, ErrorMessage = "Card number must be between 16 and 19 characters.")]
        public string CardNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Expiry month is required.")]
        [Range(1, 12, ErrorMessage = "Expiry month must be between 1 and 12.")]
        public int ExpiryMonth { get; set; }

        [Required(ErrorMessage = "Expiry year is required.")]
        [Range(2026, 2100, ErrorMessage = "Expiry year must be valid.")]
        public int ExpiryYear { get; set; }

        [Required(ErrorMessage = "CVV is required.")]
        [StringLength(4, MinimumLength = 3, ErrorMessage = "CVV must be 3 or 4 digits.")]
        public string CVV { get; set; } = string.Empty;

        public CartViewModel Cart { get; set; } = new CartViewModel();
    }
}