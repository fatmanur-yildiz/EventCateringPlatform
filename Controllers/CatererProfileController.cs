using Catering.Mvc.Data;
using Catering.Mvc.Models;
using Catering.Mvc.Models.ViewModels;
using Catering.Mvc.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Catering.Mvc.Controllers
{
    public class CatererProfileController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILoggingService _loggingService;

        public CatererProfileController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            ILoggingService loggingService)
        {
            _context = context;
            _userManager = userManager;
            _loggingService = loggingService;
        }

        [Authorize(Roles = "Caretaker")]
        [HttpGet]
        public async Task<IActionResult> MyProfile()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return Unauthorized();
            }

            var profile = await _context.CatererProfiles
                .FirstOrDefaultAsync(cp => cp.UserId == user.Id);

            if (profile == null)
            {
                profile = new CatererProfile
                {
                    UserId = user.Id,
                    ContactEmail = user.Email ?? string.Empty,
                    CompanyName = string.Empty,
                    District = string.Empty,
                    Address = string.Empty,
                    PhoneNumber = string.Empty,
                    Description = string.Empty,
                    Latitude = 39.9208,
                    Longitude = 32.8541
                };
            }

            return View(profile);
        }

        [Authorize(Roles = "Caretaker")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MyProfile(CatererProfile model)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return Unauthorized();
            }

            ModelState.Remove(nameof(CatererProfile.User));
            ModelState.Remove(nameof(CatererProfile.UserId));

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var existingProfile = await _context.CatererProfiles
                .FirstOrDefaultAsync(cp => cp.UserId == user.Id);

            if (existingProfile == null)
            {
                model.UserId = user.Id;
                model.CreatedAt = DateTime.Now;
                model.UpdatedAt = null;
                model.IsDeleted = false;
                model.DeletedAt = null;

                _context.CatererProfiles.Add(model);
                await _context.SaveChangesAsync();

                await _loggingService.LogAsync(
                    logType: "CatererProfile",
                    message: $"Caterer profile was created for {model.CompanyName}.",
                    userId: user.Id,
                    userEmail: user.Email,
                    relatedEntityType: "CatererProfile",
                    relatedEntityId: model.Id);

                return RedirectToAction(nameof(PublicProfile), new { id = model.Id });
            }
            else
            {
                existingProfile.CompanyName = model.CompanyName;
                existingProfile.District = model.District;
                existingProfile.Address = model.Address;
                existingProfile.Latitude = model.Latitude;
                existingProfile.Longitude = model.Longitude;
                existingProfile.PhoneNumber = model.PhoneNumber;
                existingProfile.ContactEmail = model.ContactEmail;
                existingProfile.Description = model.Description;
                existingProfile.UpdatedAt = DateTime.Now;

                await _context.SaveChangesAsync();

                await _loggingService.LogAsync(
                    logType: "CatererProfile",
                    message: $"Caterer profile was updated for {existingProfile.CompanyName}.",
                    userId: user.Id,
                    userEmail: user.Email,
                    relatedEntityType: "CatererProfile",
                    relatedEntityId: existingProfile.Id);

                return RedirectToAction(nameof(PublicProfile), new { id = existingProfile.Id });
            }
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> PublicProfile(int id)
        {
            var profile = await _context.CatererProfiles
                .Include(cp => cp.User)
                .FirstOrDefaultAsync(cp => cp.Id == id);

            if (profile == null)
            {
                return NotFound();
            }

            var packages = await _context.MenuItems
                .Where(m => m.UserId == profile.UserId)
                .OrderBy(m => m.EventType)
                .ThenBy(m => m.Name)
                .ToListAsync();

            var catererRatings = await _context.CatererRatings
                .Include(r => r.User)
                .Where(r => r.CatererUserId == profile.UserId)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            var packageRatings = await _context.MenuItemRatings
                .Include(r => r.User)
                .Include(r => r.MenuItem)
                .Where(r => r.MenuItem != null && r.MenuItem.UserId == profile.UserId)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            var ratingViewModel = new PublicCatererRatingViewModel
            {
                RatingCount = catererRatings.Count,

                AverageRating = catererRatings.Any()
                    ? Math.Round((decimal)catererRatings.Average(r => r.Score), 1)
                    : 0,

                CatererComments = catererRatings
                    .Where(r => !string.IsNullOrWhiteSpace(r.Comment))
                    .Select(r => new PublicCatererCommentViewModel
                    {
                        DisplayUserName = FormatPublicUserName(r.User?.FullName, r.User?.Email),
                        Score = r.Score,
                        Comment = r.Comment,
                        CreatedAt = r.CreatedAt
                    })
                    .ToList(),

                PackageComments = packageRatings
                    .Where(r => !string.IsNullOrWhiteSpace(r.Comment))
                    .Select(r => new PublicPackageCommentViewModel
                    {
                        DisplayUserName = FormatPublicUserName(r.User?.FullName, r.User?.Email),
                        PackageName = r.MenuItem?.Name ?? "Unknown Package",
                        Score = r.Score,
                        Comment = r.Comment,
                        CreatedAt = r.CreatedAt
                    })
                    .ToList()
            };

            ViewData["Packages"] = packages;
            ViewData["RatingInfo"] = ratingViewModel;

            return View(profile);
        }

        private string FormatPublicUserName(string? fullName, string? email)
        {
            if (!string.IsNullOrWhiteSpace(fullName))
            {
                return MaskFullName(fullName);
            }

            if (!string.IsNullOrWhiteSpace(email))
            {
                return MaskEmail(email);
            }

            return "Anonymous User";
        }

        private string MaskFullName(string fullName)
        {
            var parts = fullName
                .Split(' ', StringSplitOptions.RemoveEmptyEntries)
                .ToList();

            if (parts.Count == 0)
            {
                return "Anonymous User";
            }

            var maskedParts = parts.Select(part =>
            {
                if (part.Length == 1)
                {
                    return part[0] + "*";
                }

                return part[0] + new string('*', part.Length - 1);
            });

            return string.Join(" ", maskedParts);
        }

        private string MaskEmail(string email)
        {
            var parts = email.Split('@');

            if (parts.Length != 2)
            {
                return "Anonymous User";
            }

            var namePart = parts[0];
            var domainPart = parts[1];

            if (namePart.Length == 1)
            {
                return $"{namePart[0]}***@{domainPart}";
            }

            return $"{namePart[0]}***@{domainPart}";
        }
    }
}