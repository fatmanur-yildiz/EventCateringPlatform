using Catering.Mvc.Data;
using Catering.Mvc.Models;
using Catering.Mvc.Models.ViewModels;
using Catering.Mvc.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Catering.Mvc.Controllers
{
    public class MenuController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IWebHostEnvironment _environment;
        private readonly IGoogleMapsService _googleMapsService;
        private readonly GoogleMapsSettings _googleMapsSettings;

        public MenuController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            IWebHostEnvironment environment,
            IGoogleMapsService googleMapsService,
            IOptions<GoogleMapsSettings> googleMapsSettings)
        {
            _context = context;
            _userManager = userManager;
            _environment = environment;
            _googleMapsService = googleMapsService;
            _googleMapsSettings = googleMapsSettings.Value;
        }

        [Authorize(Roles = "Caretaker")]
        public IActionResult Create()
        {
            return View();
        }

        [Authorize(Roles = "Caretaker")]
        public async Task<IActionResult> MyPackages()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return Unauthorized();
            }

            var packages = await _context.MenuItems
                .Where(m => m.UserId == user.Id && !m.IsDeleted)
                .OrderBy(m => m.EventType)
                .ThenBy(m => m.Name)
                .ToListAsync();

            return View(packages);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Caretaker")]
        public async Task<IActionResult> Create(MenuItem menuItem, IFormFile? imageFile)
        {
            ModelState.Remove(nameof(MenuItem.UserId));
            ModelState.Remove(nameof(MenuItem.ImagePath));
            ModelState.Remove(nameof(MenuItem.ImageFileName));
            ModelState.Remove(nameof(MenuItem.User));
            ModelState.Remove(nameof(MenuItem.CustomizationGroups));
            ModelState.Remove(nameof(MenuItem.IsDeleted));
            ModelState.Remove(nameof(MenuItem.DeletedAt));

            if (imageFile == null || imageFile.Length == 0)
            {
                ModelState.AddModelError("ImagePath", "Image is required.");
            }

            if (menuItem.MaximumGuestCount < menuItem.MinimumGuestCount)
            {
                ModelState.AddModelError("MaximumGuestCount", "Maximum guest count cannot be smaller than minimum guest count.");
            }

            if (!ModelState.IsValid)
            {
                return View(menuItem);
            }

            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return Unauthorized();
            }

            string uploadsFolder = Path.Combine(_environment.WebRootPath, "menu-images");

            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            string uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile!.FileName);
            string filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await imageFile.CopyToAsync(fileStream);
            }

            menuItem.UserId = user.Id;
            menuItem.ImageFileName = uniqueFileName;
            menuItem.ImagePath = "/menu-images/" + uniqueFileName;
            menuItem.IsDeleted = false;
            menuItem.DeletedAt = null;

            _context.MenuItems.Add(menuItem);
            await _context.SaveChangesAsync();

            return RedirectToAction("Caretaker", "Dashboard");
        }

        [Authorize(Roles = "Caretaker")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return Unauthorized();
            }

            var menuItem = await _context.MenuItems
                .FirstOrDefaultAsync(m => m.Id == id && m.UserId == user.Id);

            if (menuItem == null)
            {
                return NotFound();
            }

            return View(menuItem);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Caretaker")]
        public async Task<IActionResult> Edit(int id, MenuItem menuItem, IFormFile? imageFile)
        {
            if (id != menuItem.Id)
            {
                return NotFound();
            }

            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return Unauthorized();
            }

            var existingMenuItem = await _context.MenuItems
                .FirstOrDefaultAsync(m => m.Id == id && m.UserId == user.Id);

            if (existingMenuItem == null)
            {
                return NotFound();
            }

            ModelState.Remove(nameof(MenuItem.UserId));
            ModelState.Remove(nameof(MenuItem.ImagePath));
            ModelState.Remove(nameof(MenuItem.ImageFileName));
            ModelState.Remove(nameof(MenuItem.User));
            ModelState.Remove(nameof(MenuItem.CustomizationGroups));
            ModelState.Remove(nameof(MenuItem.IsDeleted));
            ModelState.Remove(nameof(MenuItem.DeletedAt));

            if (menuItem.MaximumGuestCount < menuItem.MinimumGuestCount)
            {
                ModelState.AddModelError("MaximumGuestCount", "Maximum guest count cannot be smaller than minimum guest count.");
            }

            if (!ModelState.IsValid)
            {
                menuItem.ImagePath = existingMenuItem.ImagePath;
                menuItem.ImageFileName = existingMenuItem.ImageFileName;

                return View(menuItem);
            }

            existingMenuItem.Name = menuItem.Name;
            existingMenuItem.Price = menuItem.Price;
            existingMenuItem.Description = menuItem.Description;
            existingMenuItem.EventType = menuItem.EventType;
            existingMenuItem.MinimumGuestCount = menuItem.MinimumGuestCount;
            existingMenuItem.MaximumGuestCount = menuItem.MaximumGuestCount;
            existingMenuItem.ServiceDetails = menuItem.ServiceDetails;
            existingMenuItem.PackageCategory = menuItem.PackageCategory;

            if (imageFile != null && imageFile.Length > 0)
            {
                string uploadsFolder = Path.Combine(_environment.WebRootPath, "menu-images");

                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                if (!string.IsNullOrEmpty(existingMenuItem.ImageFileName))
                {
                    string oldFilePath = Path.Combine(uploadsFolder, existingMenuItem.ImageFileName);

                    if (System.IO.File.Exists(oldFilePath))
                    {
                        System.IO.File.Delete(oldFilePath);
                    }
                }

                string uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await imageFile.CopyToAsync(fileStream);
                }

                existingMenuItem.ImageFileName = uniqueFileName;
                existingMenuItem.ImagePath = "/menu-images/" + uniqueFileName;
            }

            await _context.SaveChangesAsync();

            return RedirectToAction("Caretaker", "Dashboard");
        }

        [Authorize(Roles = "Caretaker")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return Unauthorized();
            }

            var menuItem = await _context.MenuItems
                .FirstOrDefaultAsync(m => m.Id == id && m.UserId == user.Id);

            if (menuItem == null)
            {
                return NotFound();
            }

            return View(menuItem);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Caretaker")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var user = await _userManager.GetUserAsync(User);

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

            menuItem.IsDeleted = true;
            menuItem.DeletedAt = DateTime.Now;

            foreach (var group in menuItem.CustomizationGroups)
            {
                group.IsDeleted = true;
                group.DeletedAt = DateTime.Now;

                foreach (var option in group.Options)
                {
                    option.IsDeleted = true;
                    option.DeletedAt = DateTime.Now;
                }
            }

            await _context.SaveChangesAsync();

            return RedirectToAction("Caretaker", "Dashboard");
        }

        [Authorize]
        public async Task<IActionResult> Index(
            string? search,
            string? district,
            string? eventType,
            string? sortBy,
            double? userLatitude,
            double? userLongitude,
            bool showAll = false,
            int page = 1)
        {
            const int pageSize = 9;

            if (page < 1)
            {
                page = 1;
            }

            bool isLocationProvided = userLatitude.HasValue && userLongitude.HasValue;

            bool hasManualFilter =
                !string.IsNullOrWhiteSpace(search) ||
                !string.IsNullOrWhiteSpace(district) ||
                !string.IsNullOrWhiteSpace(eventType);

            double currentUserLatitude = userLatitude ?? _googleMapsSettings.DefaultUserLatitude;
            double currentUserLongitude = userLongitude ?? _googleMapsSettings.DefaultUserLongitude;

            bool isGoogleMapsConfigured = !string.IsNullOrWhiteSpace(_googleMapsSettings.ApiKey);

            var query = _context.MenuItems
                .Include(m => m.User)
                    .ThenInclude(u => u.CatererProfile)
                .Include(m => m.CustomizationGroups)
                .Where(m => !m.IsDeleted)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(m =>
                    m.Name.Contains(search) ||
                    m.Description.Contains(search) ||
                    m.PackageCategory.Contains(search) ||
                    m.EventType.Contains(search) ||
                    (m.User != null &&
                     m.User.CatererProfile != null &&
                     m.User.CatererProfile.CompanyName.Contains(search)));
            }

            if (!string.IsNullOrWhiteSpace(eventType))
            {
                query = query.Where(m => m.EventType == eventType);
            }

            if (!string.IsNullOrWhiteSpace(district))
            {
                query = query.Where(m =>
                    m.User != null &&
                    m.User.CatererProfile != null &&
                    m.User.CatererProfile.District == district);
            }

            var menuItems = await query.ToListAsync();

            var menuItemIds = menuItems.Select(m => m.Id).ToList();

            var ratingAverages = await _context.MenuItemRatings
                .Where(r => menuItemIds.Contains(r.MenuItemId))
                .GroupBy(r => r.MenuItemId)
                .Select(g => new
                {
                    MenuItemId = g.Key,
                    AverageScore = g.Average(r => r.Score)
                })
                .ToDictionaryAsync(x => x.MenuItemId, x => x.AverageScore);

            string googleMapsMessage;

            if (!isGoogleMapsConfigured)
            {
                googleMapsMessage = "Location-based distance calculation is not active yet. You can still browse packages by district, event type, price and service details.";
            }
            else if (isLocationProvided && showAll)
            {
                googleMapsMessage = "Location access is active. All catering packages are listed and can be sorted by distance.";
            }
            else if (isLocationProvided && hasManualFilter)
            {
                googleMapsMessage = "Filtered packages are shown based on your search options. Location data is still available for distance information.";
            }
            else if (isLocationProvided)
            {
                googleMapsMessage = "Nearby caterers are shown based on your location. Use Show All Packages to browse every available caterer.";
            }
            else
            {
                googleMapsMessage = "You can search by district and event type, or use location access to discover nearby caterers.";
            }

            var nearbyPackages = new List<NearbyPackageViewModel>();

            foreach (var item in menuItems)
            {
                var profile = item.User?.CatererProfile;

                var row = new NearbyPackageViewModel
                {
                    MenuItemId = item.Id,
                    PackageName = item.Name,
                    EventType = item.EventType,
                    PackageCategory = item.PackageCategory,
                    Description = item.Description,
                    ImagePath = item.ImagePath,
                    PricePerGuest = item.Price,
                    MinimumGuestCount = item.MinimumGuestCount,
                    MaximumGuestCount = item.MaximumGuestCount,
                    CatererName = profile?.CompanyName ?? item.User?.Email ?? "Unknown Caterer",
                    CatererDistrict = profile?.District ?? "Unknown District",
                    CatererAddress = profile?.Address ?? string.Empty,
                    CatererContactEmail = profile?.ContactEmail ?? item.User?.Email ?? string.Empty,
                    CatererPhoneNumber = profile?.PhoneNumber ?? string.Empty,
                    CatererLatitude = profile?.Latitude ?? 0,
                    CatererLongitude = profile?.Longitude ?? 0,
                    GoogleMapsStatusMessage = googleMapsMessage
                };

                if (isLocationProvided && profile != null)
                {
                    var distanceResult = await _googleMapsService.CalculateDistanceAsync(
                        currentUserLatitude,
                        currentUserLongitude,
                        profile.Latitude,
                        profile.Longitude);

                    row.DistanceKm = distanceResult.DistanceKm;
                    row.DurationMinutes = distanceResult.DurationMinutes;
                    row.IsNearby = distanceResult.IsNearby;
                    row.GoogleMapsStatusMessage = distanceResult.StatusMessage;

                    if (!string.IsNullOrWhiteSpace(distanceResult.StatusMessage))
                    {
                        googleMapsMessage = distanceResult.StatusMessage;
                    }
                }

                nearbyPackages.Add(row);
            }

            if (isLocationProvided && !showAll && !hasManualFilter)
            {
                nearbyPackages = nearbyPackages
                    .Where(p => p.IsNearby)
                    .ToList();
            }

            sortBy = string.IsNullOrWhiteSpace(sortBy) ? "recommended" : sortBy;

            nearbyPackages = sortBy switch
            {
                "price-low-high" => nearbyPackages
                    .OrderBy(p => p.PricePerGuest)
                    .ThenBy(p => p.PackageName)
                    .ToList(),

                "price-high-low" => nearbyPackages
                    .OrderByDescending(p => p.PricePerGuest)
                    .ThenBy(p => p.PackageName)
                    .ToList(),

                "highest-rated" => nearbyPackages
                    .OrderByDescending(p => ratingAverages.ContainsKey(p.MenuItemId) ? ratingAverages[p.MenuItemId] : 0)
                    .ThenBy(p => p.PackageName)
                    .ToList(),

                "nearest" => nearbyPackages
                    .OrderBy(p => p.DistanceKm ?? double.MaxValue)
                    .ThenBy(p => p.PackageName)
                    .ToList(),

                _ => isLocationProvided
                    ? nearbyPackages
                        .OrderByDescending(p => p.IsNearby)
                        .ThenBy(p => p.DistanceKm ?? double.MaxValue)
                        .ThenBy(p => p.PackageName)
                        .ToList()
                    : nearbyPackages
                        .OrderBy(p => p.CatererDistrict == "Çankaya" ? 0 :
                                      p.CatererDistrict == "Yenimahalle" ? 1 :
                                      p.CatererDistrict == "Gölbaşı" ? 2 :
                                      p.CatererDistrict == "Etimesgut" ? 3 :
                                      p.CatererDistrict == "Mamak" ? 4 :
                                      p.CatererDistrict == "Keçiören" ? 5 : 6)
                        .ThenBy(p => p.EventType)
                        .ThenBy(p => p.PackageName)
                        .ToList()
            };

            int totalPackages = nearbyPackages.Count;
            int totalPages = (int)Math.Ceiling(totalPackages / (double)pageSize);

            if (totalPages == 0)
            {
                totalPages = 1;
            }

            if (page > totalPages)
            {
                page = totalPages;
            }

            var pagedPackages = nearbyPackages
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            var model = new PackageBrowseViewModel
            {
                Packages = pagedPackages,
                Search = search,
                District = district,
                EventType = eventType,
                UserLatitude = isLocationProvided ? currentUserLatitude : 0,
                UserLongitude = isLocationProvided ? currentUserLongitude : 0,
                IsGoogleMapsConfigured = isGoogleMapsConfigured,
                IsLocationProvided = isLocationProvided,
                ShowAllPackages = showAll,
                GoogleMapsMessage = googleMapsMessage
            };

            ViewBag.SortBy = sortBy;
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.TotalPackages = totalPackages;
            ViewBag.PageSize = pageSize;

            return View(model);
        }

        [Authorize]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var menuItem = await _context.MenuItems
                .Include(m => m.User)
                    .ThenInclude(u => u.CatererProfile)
                .Include(m => m.CustomizationGroups)
                    .ThenInclude(g => g.Options)
                .FirstOrDefaultAsync(m => m.Id == id && !m.IsDeleted);

            if (menuItem == null)
            {
                return NotFound();
            }

            var menuRatingCount = await _context.MenuItemRatings
                .CountAsync(r => r.MenuItemId == menuItem.Id && !r.IsDeleted);

            var menuAverageRating = menuRatingCount == 0
                ? 0
                : await _context.MenuItemRatings
                    .Where(r => r.MenuItemId == menuItem.Id && !r.IsDeleted)
                    .AverageAsync(r => r.Score);

            var publicMenuRatings = await _context.MenuItemRatings
                .Include(r => r.User)
                .Include(r => r.Order)
                .Where(r =>
                    r.MenuItemId == menuItem.Id &&
                    !r.IsDeleted &&
                    r.Order != null &&
                    r.Order.Status == "Completed")
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            ViewData["MenuAverageRating"] = menuAverageRating;
            ViewData["MenuRatingCount"] = menuRatingCount;
            ViewData["PublicMenuRatings"] = publicMenuRatings;

            return View(menuItem);
        }
    }
}