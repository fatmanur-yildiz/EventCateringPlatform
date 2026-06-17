namespace Catering.Mvc.Models.ViewModels
{
    public class AdminUserRowViewModel
    {
        public string Id { get; set; } = string.Empty;

        public string FullName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

        public string Roles { get; set; } = string.Empty;

        public bool HasCatererProfile { get; set; }

        public string CatererCompanyName { get; set; } = string.Empty;
    }
}