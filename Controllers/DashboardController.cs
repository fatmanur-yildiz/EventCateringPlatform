using Catering.Mvc.Data;
using Catering.Mvc.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Catering.Mvc.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public DashboardController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Admin()
        {
            return View();
        }

        [Authorize(Roles = "Caretaker")]
        public async Task<IActionResult> Caretaker()
        {
            var user = await _userManager.GetUserAsync(HttpContext.User);

            if (user == null)
            {
                return Unauthorized();
            }

            var myMenus = await _context.MenuItems
                .Where(m => m.UserId == user.Id)
                .OrderByDescending(m => m.Id)
                .ToListAsync();

            return View(myMenus);
        }

        [Authorize(Roles = "User")]
        public IActionResult User()
        {
            return View();
        }
    }
}