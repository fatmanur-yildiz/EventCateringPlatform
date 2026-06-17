namespace Catering.Mvc.Models.ViewModels
{
    public class CartViewModel
    {
        public Queue<CartItemViewModel> Items { get; set; } = new Queue<CartItemViewModel>();

        public int TotalQuantity
        {
            get
            {
                return Items.Sum(i => i.Quantity);
            }
        }

        public decimal GrandTotal
        {
            get
            {
                return Items.Sum(i => i.LineTotal);
            }
        }

        public bool IsEmpty
        {
            get
            {
                return !Items.Any();
            }
        }
    }
}