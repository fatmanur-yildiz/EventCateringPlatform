namespace Catering.Mvc.Models.ViewModels
{
    public class PublicCatererRatingViewModel
    {
        public decimal AverageRating { get; set; }

        public int RatingCount { get; set; }

        public List<PublicCatererCommentViewModel> CatererComments { get; set; } = new List<PublicCatererCommentViewModel>();

        public List<PublicPackageCommentViewModel> PackageComments { get; set; } = new List<PublicPackageCommentViewModel>();
    }

    public class PublicCatererCommentViewModel
    {
        public string DisplayUserName { get; set; } = string.Empty;

        public int Score { get; set; }

        public string Comment { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }
    }

    public class PublicPackageCommentViewModel
    {
        public string DisplayUserName { get; set; } = string.Empty;

        public string PackageName { get; set; } = string.Empty;

        public int Score { get; set; }

        public string Comment { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }
    }
}