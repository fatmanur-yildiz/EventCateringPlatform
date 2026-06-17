using System.ComponentModel.DataAnnotations;

namespace Catering.Mvc.Models.ViewModels
{
    public class AddToCartViewModel
    {
        [Required]
        public int MenuItemId { get; set; }

        [Range(1, 100)]
        public int Quantity { get; set; } = 1;

        public List<int> SelectedOptionIds { get; set; } = new List<int>();

        // Key = CustomizationOptionId
        // Value = Addition option quantity
        public Dictionary<int, int> OptionQuantities { get; set; } = new Dictionary<int, int>();
    }
}