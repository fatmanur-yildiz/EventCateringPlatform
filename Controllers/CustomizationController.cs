using Catering.Mvc.Data;
using Catering.Mvc.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Catering.Mvc.Controllers
{
    [Authorize(Roles = "Caretaker")]
    public class CustomizationController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public CustomizationController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Manage(int id)
        {
            var user = await _userManager.GetUserAsync(HttpContext.User);
            if (user == null)
            {
                return Unauthorized();
            }

            var menuItem = await _context.MenuItems
                .Include(m => m.CustomizationGroups)
                    .ThenInclude(g => g.Options)
                .FirstOrDefaultAsync(m => m.Id == id && m.UserId == user.Id);

            if (menuItem == null)
            {
                return NotFound();
            }

            return View(menuItem);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddGroup(int menuItemId, string groupName, string groupType, bool isRequired, int minSelection, int maxSelection)
        {
            var user = await _userManager.GetUserAsync(HttpContext.User);
            if (user == null)
            {
                return Unauthorized();
            }

            var menuItem = await _context.MenuItems
                .FirstOrDefaultAsync(m => m.Id == menuItemId && m.UserId == user.Id);

            if (menuItem == null)
            {
                return NotFound();
            }

            if (string.IsNullOrWhiteSpace(groupName) || string.IsNullOrWhiteSpace(groupType))
            {
                TempData["CustomizationError"] = "Group name and group type are required.";
                return RedirectToAction("Manage", new { id = menuItemId });
            }

            var group = new CustomizationGroup
            {
                MenuItemId = menuItemId,
                GroupName = groupName,
                GroupType = groupType,
                IsRequired = isRequired,
                MinSelection = minSelection,
                MaxSelection = maxSelection,
                IsDeleted = false,
                DeletedAt = null
            };

            _context.CustomizationGroups.Add(group);
            await _context.SaveChangesAsync();

            return RedirectToAction("Manage", new { id = menuItemId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddOption(int groupId, string optionName, decimal additionalPrice, bool isDefaultSelected)
        {
            var user = await _userManager.GetUserAsync(HttpContext.User);
            if (user == null)
            {
                return Unauthorized();
            }

            var group = await _context.CustomizationGroups
                .Include(g => g.MenuItem)
                .FirstOrDefaultAsync(g => g.Id == groupId);

            if (group == null || group.MenuItem == null || group.MenuItem.UserId != user.Id)
            {
                return NotFound();
            }

            if (string.IsNullOrWhiteSpace(optionName))
            {
                TempData["CustomizationError"] = "Option name is required.";
                return RedirectToAction("Manage", new { id = group.MenuItemId });
            }

            var option = new CustomizationOption
            {
                CustomizationGroupId = groupId,
                OptionName = optionName,
                AdditionalPrice = additionalPrice,
                IsDefaultSelected = isDefaultSelected,
                IsDeleted = false,
                DeletedAt = null
            };

            _context.CustomizationOptions.Add(option);
            await _context.SaveChangesAsync();

            return RedirectToAction("Manage", new { id = group.MenuItemId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteGroup(int groupId)
        {
            var user = await _userManager.GetUserAsync(HttpContext.User);
            if (user == null)
            {
                return Unauthorized();
            }

            var group = await _context.CustomizationGroups
                .Include(g => g.MenuItem)
                .Include(g => g.Options)
                .FirstOrDefaultAsync(g => g.Id == groupId);

            if (group == null || group.MenuItem == null || group.MenuItem.UserId != user.Id)
            {
                return NotFound();
            }

            int menuItemId = group.MenuItemId;

            // Soft delete group
            group.IsDeleted = true;
            group.DeletedAt = DateTime.Now;

            // Soft delete its options too
            foreach (var option in group.Options)
            {
                option.IsDeleted = true;
                option.DeletedAt = DateTime.Now;
            }

            await _context.SaveChangesAsync();

            return RedirectToAction("Manage", new { id = menuItemId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteOption(int optionId)
        {
            var user = await _userManager.GetUserAsync(HttpContext.User);
            if (user == null)
            {
                return Unauthorized();
            }

            var option = await _context.CustomizationOptions
                .Include(o => o.CustomizationGroup)
                    .ThenInclude(g => g.MenuItem)
                .FirstOrDefaultAsync(o => o.Id == optionId);

            if (option == null || option.CustomizationGroup == null || option.CustomizationGroup.MenuItem == null || option.CustomizationGroup.MenuItem.UserId != user.Id)
            {
                return NotFound();
            }

            int menuItemId = option.CustomizationGroup.MenuItemId;

            // Soft delete option
            option.IsDeleted = true;
            option.DeletedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            return RedirectToAction("Manage", new { id = menuItemId });
        }
    }
}