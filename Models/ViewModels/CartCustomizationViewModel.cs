namespace Catering.Mvc.Models.ViewModels
{
    public class CartCustomizationViewModel
    {
        public int CustomizationGroupId { get; set; }

        public string GroupName { get; set; } = string.Empty;

        public string GroupType { get; set; } = string.Empty;

        public int CustomizationOptionId { get; set; }

        public string OptionName { get; set; } = string.Empty;

        public decimal AdditionalPrice { get; set; }

        public int Quantity { get; set; } = 1;

        public decimal LineAdditionalPrice
        {
            get
            {
                return AdditionalPrice * Quantity;
            }
        }
    }
}