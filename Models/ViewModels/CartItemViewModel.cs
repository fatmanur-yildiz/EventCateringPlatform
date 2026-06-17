namespace Catering.Mvc.Models.ViewModels
{
    public class CartItemViewModel
    {
        public string CartItemId { get; set; } = Guid.NewGuid().ToString();

        public int MenuItemId { get; set; }

        public string MenuItemName { get; set; } = string.Empty;

        public string MenuItemImagePath { get; set; } = string.Empty;

        public decimal BasePrice { get; set; }

        public int Quantity { get; set; } = 1;

        public List<CartCustomizationViewModel> SelectedCustomizations { get; set; } = new List<CartCustomizationViewModel>();

        public decimal CustomizationTotal
        {
            get
            {
                return SelectedCustomizations.Sum(c => c.LineAdditionalPrice);
            }
        }

        public decimal UnitTotal
        {
            get
            {
                return BasePrice + CustomizationTotal;
            }
        }

        public decimal LineTotal
        {
            get
            {
                return UnitTotal * Quantity;
            }
        }
    }
}