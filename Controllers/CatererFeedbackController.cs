using Catering.Mvc.Data;
using Catering.Mvc.Models;
using Catering.Mvc.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Catering.Mvc.Controllers
{
    [Authorize(Roles = "Caretaker")]
    public class CatererFeedbackController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public CatererFeedbackController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var catererUser = await _userManager.GetUserAsync(User);

            if (catererUser == null)
            {
                return Unauthorized();
            }

            var packageRatings = await _context.MenuItemRatings
                .Include(r => r.User)
                .Include(r => r.MenuItem)
                .Where(r =>
                    !r.IsDeleted &&
                    r.MenuItem != null &&
                    r.MenuItem.UserId == catererUser.Id)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            var catererRatings = await _context.CatererRatings
                .Include(r => r.User)
                .Where(r =>
                    !r.IsDeleted &&
                    r.CatererUserId == catererUser.Id)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            var packageSummaries = packageRatings
                .Where(r => r.MenuItem != null)
                .GroupBy(r => new
                {
                    r.MenuItemId,
                    PackageName = r.MenuItem!.Name,
                    EventType = r.MenuItem.EventType
                })
                .Select(g => new CatererPackageRatingSummaryViewModel
                {
                    MenuItemId = g.Key.MenuItemId,
                    PackageName = g.Key.PackageName,
                    EventType = g.Key.EventType,
                    AverageRating = g.Average(x => x.Score),
                    ReviewCount = g.Count()
                })
                .OrderByDescending(x => x.AverageRating)
                .ThenBy(x => x.PackageName)
                .ToList();

            var comments = new List<CatererCommentRowViewModel>();

            comments.AddRange(packageRatings.Select(r => new CatererCommentRowViewModel
            {
                RatingType = "Package",
                PackageName = r.MenuItem?.Name ?? "-",
                CustomerName = MaskCustomerName(r.User?.FullName, r.User?.Email),
                Score = r.Score,
                Comment = string.IsNullOrWhiteSpace(r.Comment) ? "No written comment." : r.Comment,
                CreatedAt = r.CreatedAt
            }));

            comments.AddRange(catererRatings.Select(r => new CatererCommentRowViewModel
            {
                RatingType = "Caterer",
                PackageName = "-",
                CustomerName = MaskCustomerName(r.User?.FullName, r.User?.Email),
                Score = r.Score,
                Comment = string.IsNullOrWhiteSpace(r.Comment) ? "No written comment." : r.Comment,
                CreatedAt = r.CreatedAt
            }));

            var model = new CatererFeedbackViewModel
            {
                AverageCatererRating = catererRatings.Any()
                    ? catererRatings.Average(r => r.Score)
                    : 0,

                TotalCatererReviews = catererRatings.Count,

                PackageRatings = packageSummaries,

                Comments = comments
                    .OrderByDescending(c => c.CreatedAt)
                    .ToList()
            };

            return View(model);
        }

        private static string MaskCustomerName(string? fullName, string? email)
        {
            var name = !string.IsNullOrWhiteSpace(fullName)
                ? fullName
                : email;

            if (string.IsNullOrWhiteSpace(name))
            {
                return "Customer";
            }

            return name.Length <= 2
                ? "C***"
                : name.Substring(0, 1) + "***";
        }
    }
}