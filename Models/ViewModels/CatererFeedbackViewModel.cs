using System;
using System.Collections.Generic;

namespace Catering.Mvc.Models.ViewModels
{
    public class CatererFeedbackViewModel
    {
        public double AverageCatererRating { get; set; }

        public int TotalCatererReviews { get; set; }

        public List<CatererPackageRatingSummaryViewModel> PackageRatings { get; set; } = new();

        public List<CatererCommentRowViewModel> Comments { get; set; } = new();
    }

    public class CatererPackageRatingSummaryViewModel
    {
        public int MenuItemId { get; set; }

        public string PackageName { get; set; } = string.Empty;

        public string EventType { get; set; } = string.Empty;

        public double AverageRating { get; set; }

        public int ReviewCount { get; set; }
    }

    public class CatererCommentRowViewModel
    {
        public string RatingType { get; set; } = string.Empty;

        public string PackageName { get; set; } = string.Empty;

        public string CustomerName { get; set; } = string.Empty;

        public int Score { get; set; }

        public string Comment { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }
    }
}