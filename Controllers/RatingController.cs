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
    [Authorize(Roles = "User")]
    public class RatingController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILoggingService _loggingService;

        public RatingController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            ILoggingService loggingService)
        {
            _context = context;
            _userManager = userManager;
            _loggingService = loggingService;
        }

        [HttpGet]
        public async Task<IActionResult> Create(int orderItemId)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return Unauthorized();
            }

            var orderItem = await _context.OrderItems
                .Include(oi => oi.Order)
                .Include(oi => oi.MenuItem)
                    .ThenInclude(m => m.User)
                        .ThenInclude(u => u.CatererProfile)
                .FirstOrDefaultAsync(oi => oi.Id == orderItemId);

            if (orderItem == null || orderItem.Order == null || orderItem.MenuItem == null)
            {
                return NotFound();
            }

            if (orderItem.Order.UserId != user.Id)
            {
                return Forbid();
            }

            if (orderItem.Order.Status != "Completed")
            {
                TempData["RatingMessage"] = "You can only rate completed orders.";
                return RedirectToAction("MyOrders", "Cart");
            }

            bool alreadyRated = await _context.MenuItemRatings
                .AnyAsync(r => r.UserId == user.Id && r.OrderItemId == orderItem.Id);

            if (alreadyRated)
            {
                TempData["RatingMessage"] = "You have already rated this package.";
                return RedirectToAction("MyOrders", "Cart");
            }

            var model = new RatingCreateViewModel
            {
                OrderId = orderItem.OrderId,
                OrderItemId = orderItem.Id,
                MenuItemId = orderItem.MenuItemId,
                CatererUserId = orderItem.MenuItem.UserId,
                PackageName = orderItem.MenuItemName,
                CatererName = orderItem.MenuItem.User?.CatererProfile?.CompanyName
                    ?? orderItem.MenuItem.User?.Email
                    ?? "Unknown Caterer",
                GuestCount = orderItem.Quantity,
                OrderTotal = orderItem.LineTotal
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RatingCreateViewModel model)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return Unauthorized();
            }

            var orderItem = await _context.OrderItems
                .Include(oi => oi.Order)
                .Include(oi => oi.MenuItem)
                    .ThenInclude(m => m.User)
                        .ThenInclude(u => u.CatererProfile)
                .FirstOrDefaultAsync(oi => oi.Id == model.OrderItemId);

            if (orderItem == null || orderItem.Order == null || orderItem.MenuItem == null)
            {
                return NotFound();
            }

            if (orderItem.Order.UserId != user.Id)
            {
                return Forbid();
            }

            if (orderItem.Order.Status != "Completed")
            {
                ModelState.AddModelError(string.Empty, "You can only rate completed orders.");
            }

            bool alreadyRated = await _context.MenuItemRatings
                .AnyAsync(r => r.UserId == user.Id && r.OrderItemId == orderItem.Id);

            if (alreadyRated)
            {
                ModelState.AddModelError(string.Empty, "You have already rated this package.");
            }

            if (!ModelState.IsValid)
            {
                model.PackageName = orderItem.MenuItemName;
                model.CatererName = orderItem.MenuItem.User?.CatererProfile?.CompanyName
                    ?? orderItem.MenuItem.User?.Email
                    ?? "Unknown Caterer";
                model.GuestCount = orderItem.Quantity;
                model.OrderTotal = orderItem.LineTotal;
                model.MenuItemId = orderItem.MenuItemId;
                model.OrderId = orderItem.OrderId;
                model.CatererUserId = orderItem.MenuItem.UserId;

                return View(model);
            }

            var menuRating = new MenuItemRating
            {
                OrderId = orderItem.OrderId,
                OrderItemId = orderItem.Id,
                MenuItemId = orderItem.MenuItemId,
                UserId = user.Id,
                Score = model.MenuItemScore,
                Comment = model.MenuItemComment ?? string.Empty,
                CreatedAt = DateTime.Now,
                IsDeleted = false,
                DeletedAt = null
            };

            var catererRatingAlreadyExists = await _context.CatererRatings
                .AnyAsync(r =>
                    r.UserId == user.Id &&
                    r.OrderId == orderItem.OrderId &&
                    r.CatererUserId == orderItem.MenuItem.UserId);

            _context.MenuItemRatings.Add(menuRating);

            if (!catererRatingAlreadyExists)
            {
                var catererRating = new CatererRating
                {
                    OrderId = orderItem.OrderId,
                    UserId = user.Id,
                    CatererUserId = orderItem.MenuItem.UserId,
                    Score = model.CatererScore,
                    Comment = model.CatererComment ?? string.Empty,
                    CreatedAt = DateTime.Now,
                    IsDeleted = false,
                    DeletedAt = null
                };

                _context.CatererRatings.Add(catererRating);
            }

            await _context.SaveChangesAsync();

            await _loggingService.LogAsync(
                logType: "Rating",
                message: $"User submitted a package rating for OrderItem #{orderItem.Id}.",
                userId: user.Id,
                userEmail: user.Email,
                relatedEntityType: "OrderItem",
                relatedEntityId: orderItem.Id);

            TempData["RatingMessage"] = "Thank you. Your rating and comment were submitted successfully.";

            return RedirectToAction("MyOrders", "Cart");
        }
    }
}