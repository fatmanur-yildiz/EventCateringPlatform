namespace Catering.Mvc.Models.ViewModels
{
    public class AdminRatingRowViewModel
    {
        public string RatingType { get; set; } = string.Empty;

        public int RatingId { get; set; }

        public int? OrderId { get; set; }

        public string UserFullName { get; set; } = string.Empty;

        public string UserEmail { get; set; } = string.Empty;

        public string CatererName { get; set; } = string.Empty;

        public string PackageName { get; set; } = string.Empty;

        public int Score { get; set; }

        public string Comment { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }
    }
}