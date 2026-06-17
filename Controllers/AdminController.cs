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
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILoggingService _loggingService;

        private const int PageSize = 10;

        public AdminController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            ILoggingService loggingService)
        {
            _context = context;
            _userManager = userManager;
            _loggingService = loggingService;
        }

        public async Task<IActionResult> Users(string? search, string? status, int page = 1)
        {
            var allUsers = await _context.Users
                .OrderBy(u => u.Email)
                .ToListAsync();

            var rows = new List<AdminAccountRowViewModel>();

            foreach (var user in allUsers)
            {
                var roles = await _userManager.GetRolesAsync(user);

                if (!roles.Contains("User"))
                {
                    continue;
                }

                var userOrders = await _context.Orders
                    .Where(o => o.UserId == user.Id && !o.IsDeleted)
                    .ToListAsync();

                var isLocked = user.LockoutEnd.HasValue &&
                               user.LockoutEnd.Value > DateTimeOffset.Now;

                rows.Add(new AdminAccountRowViewModel
                {
                    Id = user.Id,
                    FullName = string.IsNullOrWhiteSpace(user.FullName) ? "-" : user.FullName,
                    Email = user.Email ?? "-",
                    PhoneNumber = string.IsNullOrWhiteSpace(user.PhoneNumber) ? "-" : user.PhoneNumber,
                    Address = "-",
                    District = "-",
                    RegisterDate = "-",
                    Role = "User",
                    TotalOrders = userOrders.Count,
                    TotalSpent = userOrders.Sum(o => o.TotalPrice),
                    AccountStatus = isLocked ? "Passive / Locked" : "Active",
                    PasswordMask = "********"
                });
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                rows = rows
                    .Where(u =>
                        u.FullName.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                        u.Email.Contains(search, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            if (!string.IsNullOrWhiteSpace(status))
            {
                rows = rows
                    .Where(u => u.AccountStatus.Contains(status, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            ViewData["Search"] = search;
            ViewData["Status"] = status;

            await _loggingService.LogAsync(
                logType: "Admin",
                message: "Admin viewed normal users table.",
                userEmail: User.Identity?.Name,
                relatedEntityType: "Users");

            return View(PaginatedList<AdminAccountRowViewModel>.Create(rows, page, PageSize));
        }

        public async Task<IActionResult> Admins(string? search, string? status, int page = 1)
        {
            var allUsers = await _context.Users
                .OrderBy(u => u.Email)
                .ToListAsync();

            var rows = new List<AdminAccountRowViewModel>();

            foreach (var user in allUsers)
            {
                var roles = await _userManager.GetRolesAsync(user);

                if (!roles.Contains("Admin"))
                {
                    continue;
                }

                var isLocked = user.LockoutEnd.HasValue &&
                               user.LockoutEnd.Value > DateTimeOffset.Now;

                rows.Add(new AdminAccountRowViewModel
                {
                    Id = user.Id,
                    FullName = string.IsNullOrWhiteSpace(user.FullName) ? "-" : user.FullName,
                    Email = user.Email ?? "-",
                    PhoneNumber = string.IsNullOrWhiteSpace(user.PhoneNumber) ? "-" : user.PhoneNumber,
                    Address = "-",
                    District = "-",
                    RegisterDate = "-",
                    Role = "Admin",
                    TotalOrders = 0,
                    TotalSpent = 0,
                    AccountStatus = isLocked ? "Passive / Locked" : "Active",
                    PasswordMask = "********"
                });
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                rows = rows
                    .Where(u =>
                        u.FullName.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                        u.Email.Contains(search, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            if (!string.IsNullOrWhiteSpace(status))
            {
                rows = rows
                    .Where(u => u.AccountStatus.Contains(status, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            ViewData["Search"] = search;
            ViewData["Status"] = status;

            await _loggingService.LogAsync(
                logType: "Admin",
                message: "Admin viewed admin accounts table.",
                userEmail: User.Identity?.Name,
                relatedEntityType: "Admins");

            return View(PaginatedList<AdminAccountRowViewModel>.Create(rows, page, PageSize));
        }

        public async Task<IActionResult> Caterers(string? search, string? district, string? status, int page = 1)
        {
            var caterers = await _context.CatererProfiles
                .Include(c => c.User)
                .OrderBy(c => c.CompanyName)
                .ToListAsync();

            var allOrders = await _context.Orders
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.MenuItem)
                .Where(o => !o.IsDeleted)
                .ToListAsync();

            var allRatings = await _context.CatererRatings
                .Include(r => r.CatererUser)
                .ToListAsync();

            var rows = new List<AdminCatererRowViewModel>();

            foreach (var caterer in caterers)
            {
                var catererOrders = allOrders
                    .Where(o => o.OrderItems.Any(oi =>
                        oi.MenuItem != null &&
                        oi.MenuItem.UserId == caterer.UserId))
                    .ToList();

                var catererRatings = allRatings
                    .Where(r =>
                        r.CatererUser != null &&
                        r.CatererUser.Id == caterer.UserId)
                    .ToList();

                var totalPackages = await _context.MenuItems
                    .CountAsync(m => m.UserId == caterer.UserId && !m.IsDeleted);

                var averageRating = catererRatings.Any()
                    ? catererRatings.Average(r => r.Score)
                    : 0;

                rows.Add(new AdminCatererRowViewModel
                {
                    UserId = caterer.UserId,
                    CompanyName = caterer.CompanyName,
                    OwnerName = caterer.User?.FullName ?? "-",
                    Email = caterer.ContactEmail,
                    Phone = caterer.PhoneNumber,
                    Address = caterer.Address,
                    District = caterer.District,
                    ServiceArea = $"{caterer.District}, Ankara",
                    AverageRating = averageRating,
                    TotalPackages = totalPackages,
                    TotalOrders = catererOrders.Count,
                    TotalRevenue = catererOrders.Sum(o => o.TotalPrice),
                    Status = caterer.IsDeleted ? "Passive / Deleted" : "Active"
                });
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                rows = rows
                    .Where(c =>
                        c.CompanyName.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                        c.OwnerName.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                        c.Email.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                        c.Address.Contains(search, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            if (!string.IsNullOrWhiteSpace(district))
            {
                rows = rows
                    .Where(c => c.District.Equals(district, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            if (!string.IsNullOrWhiteSpace(status))
            {
                rows = rows
                    .Where(c => c.Status.Contains(status, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            ViewData["Search"] = search;
            ViewData["District"] = district;
            ViewData["Status"] = status;

            await _loggingService.LogAsync(
                logType: "Admin",
                message: "Admin viewed caterers table.",
                userEmail: User.Identity?.Name,
                relatedEntityType: "CatererProfile");

            return View(PaginatedList<AdminCatererRowViewModel>.Create(rows, page, PageSize));
        }

        public async Task<IActionResult> Packages(
            string? search,
            string? eventType,
            string? catererName,
            int page = 1)
        {
            var query = _context.MenuItems
                .Include(m => m.User)
                    .ThenInclude(u => u.CatererProfile)
                .OrderBy(m => m.EventType)
                .ThenBy(m => m.Name)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(m =>
                    m.Name.Contains(search) ||
                    m.Description.Contains(search) ||
                    m.PackageCategory.Contains(search));
            }

            if (!string.IsNullOrWhiteSpace(eventType))
            {
                query = query.Where(m => m.EventType == eventType);
            }

            if (!string.IsNullOrWhiteSpace(catererName))
            {
                query = query.Where(m =>
                    m.User != null &&
                    m.User.CatererProfile != null &&
                    m.User.CatererProfile.CompanyName.Contains(catererName));
            }

            var packages = await query.ToListAsync();

            ViewData["Search"] = search;
            ViewData["EventType"] = eventType;
            ViewData["CatererName"] = catererName;

            await _loggingService.LogAsync(
                logType: "Admin",
                message: "Admin viewed packages table.",
                userEmail: User.Identity?.Name,
                relatedEntityType: "MenuItem");

            return View(PaginatedList<MenuItem>.Create(packages, page, PageSize));
        }

        public async Task<IActionResult> Orders(
            string? userEmail,
            string? catererName,
            DateTime? startDate,
            DateTime? endDate,
            string? status,
            int page = 1)
        {
            var query = _context.Orders
                .Include(o => o.User)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.MenuItem)
                        .ThenInclude(m => m.User)
                            .ThenInclude(u => u.CatererProfile)
                .OrderByDescending(o => o.CreatedAt)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(userEmail))
            {
                query = query.Where(o =>
                    o.User != null &&
                    o.User.Email != null &&
                    o.User.Email.Contains(userEmail));
            }

            if (!string.IsNullOrWhiteSpace(catererName))
            {
                query = query.Where(o =>
                    o.OrderItems.Any(oi =>
                        oi.MenuItem != null &&
                        oi.MenuItem.User != null &&
                        oi.MenuItem.User.CatererProfile != null &&
                        oi.MenuItem.User.CatererProfile.CompanyName.Contains(catererName)));
            }

            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(o => o.Status == status);
            }

            if (startDate.HasValue)
            {
                query = query.Where(o => o.CreatedAt >= startDate.Value);
            }

            if (endDate.HasValue)
            {
                query = query.Where(o => o.CreatedAt <= endDate.Value.AddDays(1));
            }

            var orders = await query.ToListAsync();

            ViewData["UserEmail"] = userEmail;
            ViewData["CatererName"] = catererName;
            ViewData["StartDate"] = startDate?.ToString("yyyy-MM-dd");
            ViewData["EndDate"] = endDate?.ToString("yyyy-MM-dd");
            ViewData["Status"] = status;

            await _loggingService.LogAsync(
                logType: "Admin",
                message: "Admin viewed orders table.",
                userEmail: User.Identity?.Name,
                relatedEntityType: "Order");

            return View(PaginatedList<Order>.Create(orders, page, PageSize));
        }

        public async Task<IActionResult> Payments(string? userEmail, string? status, int page = 1)
        {
            var query = _context.Orders
                .Include(o => o.User)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.MenuItem)
                        .ThenInclude(m => m.User)
                            .ThenInclude(u => u.CatererProfile)
                .Where(o => !o.IsDeleted)
                .OrderByDescending(o => o.CreatedAt)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(userEmail))
            {
                query = query.Where(o =>
                    o.User != null &&
                    o.User.Email != null &&
                    o.User.Email.Contains(userEmail));
            }

            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(o => o.Status == status);
            }

            var payments = await query.ToListAsync();

            ViewData["UserEmail"] = userEmail;
            ViewData["Status"] = status;

            await _loggingService.LogAsync(
                logType: "Admin",
                message: "Admin viewed payments table.",
                userEmail: User.Identity?.Name,
                relatedEntityType: "Payments");

            return View(PaginatedList<Order>.Create(payments, page, PageSize));
        }

        public async Task<IActionResult> Ratings(
            string? ratingType,
            string? userEmail,
            string? catererName,
            string? packageName,
            DateTime? startDate,
            DateTime? endDate,
            int page = 1)
        {
            var rows = new List<AdminRatingRowViewModel>();

            var packageRatings = await _context.MenuItemRatings
                .Include(r => r.User)
                .Include(r => r.MenuItem)
                    .ThenInclude(m => m.User)
                        .ThenInclude(u => u.CatererProfile)
                .Include(r => r.Order)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            foreach (var rating in packageRatings)
            {
                rows.Add(new AdminRatingRowViewModel
                {
                    RatingType = "Package",
                    RatingId = rating.Id,
                    OrderId = rating.OrderId,
                    UserFullName = rating.User?.FullName ?? string.Empty,
                    UserEmail = rating.User?.Email ?? string.Empty,
                    PackageName = rating.MenuItem?.Name ?? "Unknown Package",
                    CatererName = rating.MenuItem?.User?.CatererProfile?.CompanyName
                        ?? rating.MenuItem?.User?.Email
                        ?? "Unknown Caterer",
                    Score = rating.Score,
                    Comment = rating.Comment,
                    CreatedAt = rating.CreatedAt
                });
            }

            var catererRatings = await _context.CatererRatings
                .Include(r => r.User)
                .Include(r => r.CatererUser)
                    .ThenInclude(u => u.CatererProfile)
                .Include(r => r.Order)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            foreach (var rating in catererRatings)
            {
                rows.Add(new AdminRatingRowViewModel
                {
                    RatingType = "Caterer",
                    RatingId = rating.Id,
                    OrderId = rating.OrderId,
                    UserFullName = rating.User?.FullName ?? string.Empty,
                    UserEmail = rating.User?.Email ?? string.Empty,
                    PackageName = "-",
                    CatererName = rating.CatererUser?.CatererProfile?.CompanyName
                        ?? rating.CatererUser?.Email
                        ?? "Unknown Caterer",
                    Score = rating.Score,
                    Comment = rating.Comment,
                    CreatedAt = rating.CreatedAt
                });
            }

            if (!string.IsNullOrWhiteSpace(ratingType))
            {
                rows = rows
                    .Where(r => r.RatingType.Equals(ratingType, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            if (!string.IsNullOrWhiteSpace(userEmail))
            {
                rows = rows
                    .Where(r => r.UserEmail.Contains(userEmail, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            if (!string.IsNullOrWhiteSpace(catererName))
            {
                rows = rows
                    .Where(r => r.CatererName.Contains(catererName, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            if (!string.IsNullOrWhiteSpace(packageName))
            {
                rows = rows
                    .Where(r => r.PackageName.Contains(packageName, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            if (startDate.HasValue)
            {
                rows = rows
                    .Where(r => r.CreatedAt >= startDate.Value)
                    .ToList();
            }

            if (endDate.HasValue)
            {
                rows = rows
                    .Where(r => r.CreatedAt <= endDate.Value.AddDays(1))
                    .ToList();
            }

            rows = rows
                .OrderByDescending(r => r.CreatedAt)
                .ToList();

            ViewData["RatingType"] = ratingType;
            ViewData["UserEmail"] = userEmail;
            ViewData["CatererName"] = catererName;
            ViewData["PackageName"] = packageName;
            ViewData["StartDate"] = startDate?.ToString("yyyy-MM-dd");
            ViewData["EndDate"] = endDate?.ToString("yyyy-MM-dd");

            await _loggingService.LogAsync(
                logType: "Admin",
                message: "Admin viewed ratings table.",
                userEmail: User.Identity?.Name,
                relatedEntityType: "Ratings");

            return View(PaginatedList<AdminRatingRowViewModel>.Create(rows, page, PageSize));
        }

        public async Task<IActionResult> Logs(
            string? logType,
            string? userEmail,
            DateTime? startDate,
            DateTime? endDate,
            int page = 1)
        {
            var logsQuery = _context.SystemLogs
                .OrderByDescending(l => l.CreatedAt)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(logType))
            {
                logsQuery = logsQuery.Where(l => l.LogType == logType);
            }

            if (!string.IsNullOrWhiteSpace(userEmail))
            {
                logsQuery = logsQuery.Where(l =>
                    l.UserEmail != null &&
                    l.UserEmail.Contains(userEmail));
            }

            if (startDate.HasValue)
            {
                logsQuery = logsQuery.Where(l => l.CreatedAt >= startDate.Value);
            }

            if (endDate.HasValue)
            {
                logsQuery = logsQuery.Where(l => l.CreatedAt <= endDate.Value.AddDays(1));
            }

            var logs = await logsQuery.ToListAsync();

            ViewData["LogType"] = logType;
            ViewData["UserEmail"] = userEmail;
            ViewData["StartDate"] = startDate?.ToString("yyyy-MM-dd");
            ViewData["EndDate"] = endDate?.ToString("yyyy-MM-dd");

            await _loggingService.LogAsync(
                logType: "Admin",
                message: "Admin viewed system logs table.",
                userEmail: User.Identity?.Name,
                relatedEntityType: "SystemLog");

            return View(PaginatedList<SystemLog>.Create(logs, page, PageSize));
        }

        public async Task<IActionResult> Emails(
            string? userEmail,
            string? search,
            DateTime? startDate,
            DateTime? endDate,
            int page = 1)
        {
            var query = _context.SystemLogs
                .Where(l =>
                    l.LogType == "Email" ||
                    l.Message.Contains("email") ||
                    l.Message.Contains("Email"))
                .OrderByDescending(l => l.CreatedAt)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(userEmail))
            {
                query = query.Where(l =>
                    l.UserEmail != null &&
                    l.UserEmail.Contains(userEmail));
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(l =>
                    l.Message.Contains(search) ||
                    (l.RelatedEntityType != null &&
                     l.RelatedEntityType.Contains(search)));
            }

            if (startDate.HasValue)
            {
                query = query.Where(l => l.CreatedAt >= startDate.Value);
            }

            if (endDate.HasValue)
            {
                query = query.Where(l => l.CreatedAt <= endDate.Value.AddDays(1));
            }

            var logs = await query.ToListAsync();

            ViewData["UserEmail"] = userEmail;
            ViewData["Search"] = search;
            ViewData["StartDate"] = startDate?.ToString("yyyy-MM-dd");
            ViewData["EndDate"] = endDate?.ToString("yyyy-MM-dd");

            await _loggingService.LogAsync(
                logType: "Admin",
                message: "Admin viewed email records page.",
                userEmail: User.Identity?.Name,
                relatedEntityType: "Email");

            return View(PaginatedList<SystemLog>.Create(logs, page, PageSize));
        }

        public async Task<IActionResult> Documents(
            string? userEmail,
            string? catererName,
            DateTime? startDate,
            DateTime? endDate,
            int page = 1)
        {
            var query = _context.Orders
                .Include(o => o.User)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.MenuItem)
                        .ThenInclude(m => m.User)
                            .ThenInclude(u => u.CatererProfile)
                .Where(o => !o.IsDeleted)
                .OrderByDescending(o => o.CreatedAt)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(userEmail))
            {
                query = query.Where(o =>
                    o.User != null &&
                    o.User.Email != null &&
                    o.User.Email.Contains(userEmail));
            }

            if (!string.IsNullOrWhiteSpace(catererName))
            {
                query = query.Where(o =>
                    o.OrderItems.Any(oi =>
                        oi.MenuItem != null &&
                        oi.MenuItem.User != null &&
                        oi.MenuItem.User.CatererProfile != null &&
                        oi.MenuItem.User.CatererProfile.CompanyName.Contains(catererName)));
            }

            if (startDate.HasValue)
            {
                query = query.Where(o => o.CreatedAt >= startDate.Value);
            }

            if (endDate.HasValue)
            {
                query = query.Where(o => o.CreatedAt <= endDate.Value.AddDays(1));
            }

            var orders = await query.ToListAsync();

            ViewData["UserEmail"] = userEmail;
            ViewData["CatererName"] = catererName;
            ViewData["StartDate"] = startDate?.ToString("yyyy-MM-dd");
            ViewData["EndDate"] = endDate?.ToString("yyyy-MM-dd");

            await _loggingService.LogAsync(
                logType: "Admin",
                message: "Admin viewed order documents page.",
                userEmail: User.Identity?.Name,
                relatedEntityType: "Documents");

            return View(PaginatedList<Order>.Create(orders, page, PageSize));
        }

        public async Task<IActionResult> LiveCalls(
            string? userEmail,
            string? search,
            DateTime? startDate,
            DateTime? endDate,
            int page = 1)
        {
            var query = _context.SystemLogs
                .Where(l =>
                    l.LogType == "LiveCall" ||
                    l.RelatedEntityType == "LiveCall" ||
                    l.Message.Contains("live call") ||
                    l.Message.Contains("Live Call") ||
                    l.Message.Contains("call"))
                .OrderByDescending(l => l.CreatedAt)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(userEmail))
            {
                query = query.Where(l =>
                    l.UserEmail != null &&
                    l.UserEmail.Contains(userEmail));
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(l =>
                    l.Message.Contains(search) ||
                    (l.RelatedEntityType != null &&
                     l.RelatedEntityType.Contains(search)));
            }

            if (startDate.HasValue)
            {
                query = query.Where(l => l.CreatedAt >= startDate.Value);
            }

            if (endDate.HasValue)
            {
                query = query.Where(l => l.CreatedAt <= endDate.Value.AddDays(1));
            }

            var logs = await query.ToListAsync();

            ViewData["UserEmail"] = userEmail;
            ViewData["Search"] = search;
            ViewData["StartDate"] = startDate?.ToString("yyyy-MM-dd");
            ViewData["EndDate"] = endDate?.ToString("yyyy-MM-dd");

            await _loggingService.LogAsync(
                logType: "Admin",
                message: "Admin viewed live call records page.",
                userEmail: User.Identity?.Name,
                relatedEntityType: "LiveCall");

            return View(PaginatedList<SystemLog>.Create(logs, page, PageSize));
        }

        public IActionResult Settings()
        {
            return View();
        }
    }
}