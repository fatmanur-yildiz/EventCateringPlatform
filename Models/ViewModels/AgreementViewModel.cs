namespace Catering.Mvc.Models.ViewModels
{
    public class AgreementViewModel
    {
        public CartViewModel Cart { get; set; } = new CartViewModel();

        public bool IsAccepted { get; set; }

        public string CustomerFullName { get; set; } = string.Empty;

        public string Notes { get; set; } = string.Empty;
    }
}