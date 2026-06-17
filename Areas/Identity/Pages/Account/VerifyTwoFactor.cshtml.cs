#nullable disable

using System;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using Catering.Mvc.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;

namespace Catering.Mvc.Areas.Identity.Pages.Account
{
    public class VerifyTwoFactorModel : PageModel
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly ILogger<VerifyTwoFactorModel> _logger;

        public VerifyTwoFactorModel(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            ILogger<VerifyTwoFactorModel> logger)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _logger = logger;
        }

        [BindProperty]
        public InputModel Input { get; set; }

        public int RemainingSeconds { get; set; }

        public class InputModel
        {
            [Required]
            [StringLength(6, MinimumLength = 6, ErrorMessage = "The verification code must be 6 digits.")]
            public string Code { get; set; }
        }

        public IActionResult OnGet()
        {
            var userId = HttpContext.Session.GetString("TwoFactorUserId");
            var expiresAtUnixText = HttpContext.Session.GetString("TwoFactorExpiresAtUnix");

            if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(expiresAtUnixText))
            {
                return RedirectToPage("./Login");
            }

            if (!long.TryParse(expiresAtUnixText, out var expiresAtUnix))
            {
                ClearTwoFactorSession();
                return RedirectToPage("./Login");
            }

            var nowUnix = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            RemainingSeconds = Math.Max(0, (int)(expiresAtUnix - nowUnix));

            if (RemainingSeconds <= 0)
            {
                ClearTwoFactorSession();
                return RedirectToPage("./Login");
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var expiresAtUnixText = HttpContext.Session.GetString("TwoFactorExpiresAtUnix");

            if (!string.IsNullOrWhiteSpace(expiresAtUnixText) &&
                long.TryParse(expiresAtUnixText, out var expiresAtUnixForView))
            {
                var nowUnixForView = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
                RemainingSeconds = Math.Max(0, (int)(expiresAtUnixForView - nowUnixForView));
            }

            if (!ModelState.IsValid)
            {
                return Page();
            }

            var userId = HttpContext.Session.GetString("TwoFactorUserId");
            var expectedCode = HttpContext.Session.GetString("TwoFactorCode");
            var rememberMeText = HttpContext.Session.GetString("TwoFactorRememberMe");
            var returnUrl = HttpContext.Session.GetString("TwoFactorReturnUrl") ?? Url.Content("~/");

            if (string.IsNullOrWhiteSpace(userId) ||
                string.IsNullOrWhiteSpace(expectedCode) ||
                string.IsNullOrWhiteSpace(expiresAtUnixText))
            {
                ModelState.AddModelError(string.Empty, "Verification session expired. Please login again.");
                ClearTwoFactorSession();
                return Page();
            }

            if (!long.TryParse(expiresAtUnixText, out var expiresAtUnix))
            {
                ModelState.AddModelError(string.Empty, "Verification session expired. Please login again.");
                ClearTwoFactorSession();
                return Page();
            }

            var nowUnix = DateTimeOffset.UtcNow.ToUnixTimeSeconds();

            if (nowUnix > expiresAtUnix)
            {
                ModelState.AddModelError(string.Empty, "Verification code expired. Please login again.");
                ClearTwoFactorSession();
                RemainingSeconds = 0;
                return Page();
            }

            if (Input.Code.Trim() != expectedCode)
            {
                ModelState.AddModelError(string.Empty, "Invalid verification code.");
                return Page();
            }

            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "User could not be found. Please login again.");
                ClearTwoFactorSession();
                return Page();
            }

            var rememberMe = rememberMeText == "true";

            await _signInManager.SignInAsync(user, rememberMe);

            ClearTwoFactorSession();

            _logger.LogInformation("User completed email-based two-factor authentication.");

            return await RedirectByRoleAsync(user, returnUrl);
        }

        private void ClearTwoFactorSession()
        {
            HttpContext.Session.Remove("TwoFactorUserId");
            HttpContext.Session.Remove("TwoFactorCode");
            HttpContext.Session.Remove("TwoFactorExpiresAtUnix");
            HttpContext.Session.Remove("TwoFactorRememberMe");
            HttpContext.Session.Remove("TwoFactorReturnUrl");
        }

        private async Task<IActionResult> RedirectByRoleAsync(ApplicationUser user, string returnUrl)
        {
            if (await _userManager.IsInRoleAsync(user, "Admin"))
            {
                return RedirectToAction("Admin", "Dashboard");
            }

            if (await _userManager.IsInRoleAsync(user, "Caretaker"))
            {
                return RedirectToAction("Caretaker", "Dashboard");
            }

            if (await _userManager.IsInRoleAsync(user, "User"))
            {
                return RedirectToAction("User", "Dashboard");
            }

            return LocalRedirect(returnUrl);
        }
    }
}