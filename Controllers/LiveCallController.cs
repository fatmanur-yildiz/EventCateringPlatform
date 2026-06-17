using Catering.Mvc.Data;
using Catering.Mvc.Models;
using Catering.Mvc.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Catering.Mvc.Controllers
{
    [Authorize]
    public class LiveCallController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILoggingService _loggingService;

        public LiveCallController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            ILoggingService loggingService)
        {
            _context = context;
            _userManager = userManager;
            _loggingService = loggingService;
        }

        [Authorize(Roles = "Caretaker")]
        public async Task<IActionResult> ReceivedOrders()
        {
            var currentUser = await _userManager.GetUserAsync(User);

            if (currentUser == null)
            {
                return Unauthorized();
            }

            var orders = await _context.Orders
                .Include(o => o.User)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.SelectedCustomizations)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.MenuItem)
                .Where(o => o.OrderItems.Any(oi =>
                    oi.MenuItem != null &&
                    oi.MenuItem.UserId == currentUser.Id))
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();

            return View(orders);
        }

        public async Task<IActionResult> Room(int orderId)
        {
            var order = await _context.Orders
                .Include(o => o.User)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.MenuItem)
                        .ThenInclude(m => m.User)
                            .ThenInclude(u => u.CatererProfile)
                .FirstOrDefaultAsync(o => o.Id == orderId);

            if (order == null)
            {
                return NotFound();
            }

            if (order.Status != "Completed")
            {
                return Forbid();
            }

            if (!await CanAccessOrderCallAsync(order))
            {
                return Forbid();
            }

            var firstCatererProfile = order.OrderItems
                .Select(oi => oi.MenuItem?.User?.CatererProfile)
                .FirstOrDefault(cp => cp != null);

            ViewData["OrderId"] = order.Id;
            ViewData["RoomName"] = $"order-{order.Id}";
            ViewData["CustomerName"] = order.User?.FullName ?? order.User?.Email ?? "Customer";
            ViewData["CatererName"] = firstCatererProfile?.CompanyName ?? "Caterer";
            ViewData["CurrentUserEmail"] = User.Identity?.Name ?? "Unknown User";

            await _loggingService.LogAsync(
                logType: "LiveCall",
                message: $"Live call room opened for Order #{order.Id}.",
                userEmail: User.Identity?.Name,
                relatedEntityType: "Order",
                relatedEntityId: order.Id);

            return View(order);
        }

        private async Task<bool> CanAccessOrderCallAsync(Order order)
        {
            var currentUser = await _userManager.GetUserAsync(User);

            if (currentUser == null)
            {
                return false;
            }

            if (User.IsInRole("Admin"))
            {
                return true;
            }

            if (User.IsInRole("User") && order.UserId == currentUser.Id)
            {
                return true;
            }

            if (User.IsInRole("Caretaker"))
            {
                return order.OrderItems.Any(oi =>
                    oi.MenuItem != null &&
                    oi.MenuItem.UserId == currentUser.Id);
            }

            return false;
        }
    }
}