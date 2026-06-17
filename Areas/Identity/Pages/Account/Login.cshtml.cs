// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
#nullable disable

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Security.Cryptography;
using System.Threading.Tasks;
using Catering.Mvc.Models;
using Catering.Mvc.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Catering.Mvc.Areas.Identity.Pages.Account
{
    public class LoginModel : PageModel
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IEmailService _emailService;
        private readonly EmailSettings _emailSettings;
        private readonly ILogger<LoginModel> _logger;

        public LoginModel(
            SignInManager<ApplicationUser> signInManager,
            UserManager<ApplicationUser> userManager,
            IEmailService emailService,
            IOptions<EmailSettings> emailSettings,
            ILogger<LoginModel> logger)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _emailService = emailService;
            _emailSettings = emailSettings.Value;
            _logger = logger;
        }

        [BindProperty]
        public InputModel Input { get; set; }

        public IList<AuthenticationScheme> ExternalLogins { get; set; }

        public string ReturnUrl { get; set; }

        [TempData]
        public string ErrorMessage { get; set; }

        public class InputModel
        {
            [Required]
            [EmailAddress]
            public string Email { get; set; }

            [Required]
            [DataType(DataType.Password)]
            public string Password { get; set; }

            [Display(Name = "Remember me?")]
            public bool RememberMe { get; set; }
        }

        public async Task OnGetAsync(string returnUrl = null)
        {
            if (!string.IsNullOrEmpty(ErrorMessage))
            {
                ModelState.AddModelError(string.Empty, ErrorMessage);
            }

            returnUrl ??= Url.Content("~/");

            await HttpContext.SignOutAsync(IdentityConstants.ExternalScheme);

            ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();

            ReturnUrl = returnUrl;
        }

        public async Task<IActionResult> OnPostAsync(string returnUrl = null)
        {
            returnUrl ??= Url.Content("~/");

            ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();

            if (!ModelState.IsValid)
            {
                return Page();
            }

            var user = await _userManager.FindByEmailAsync(Input.Email);

            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                return Page();
            }

            var result = await _signInManager.CheckPasswordSignInAsync(
                user,
                Input.Password,
                lockoutOnFailure: false);

            if (result.IsLockedOut)
            {
                _logger.LogWarning("User account locked out.");
                return RedirectToPage("./Lockout");
            }

            if (!result.Succeeded)
            {
                ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                return Page();
            }

            if (!IsEmailTwoFactorConfigured())
            {
                _logger.LogWarning("Email-based 2FA is skipped because SMTP settings are not configured.");
                await _signInManager.SignInAsync(user, Input.RememberMe);
                return await RedirectByRoleAsync(user, returnUrl);
            }

            var code = RandomNumberGenerator.GetInt32(100000, 999999).ToString();

            HttpContext.Session.SetString("TwoFactorUserId", user.Id);
            HttpContext.Session.SetString("TwoFactorCode", code);
            var expiresAtUnix = DateTimeOffset.UtcNow.AddMinutes(3).ToUnixTimeSeconds();
HttpContext.Session.SetString("TwoFactorExpiresAtUnix", expiresAtUnix.ToString());
            HttpContext.Session.SetString("TwoFactorRememberMe", Input.RememberMe ? "true" : "false");
            HttpContext.Session.SetString("TwoFactorReturnUrl", returnUrl);

            var htmlBody = $@"
                <div style='font-family: Arial, sans-serif; line-height: 1.6; color: #3b2b25;'>
                    <h2>Eatopia Events Login Verification</h2>
                    <p>Hello {user.FullName ?? user.Email},</p>
                    <p>Your two-factor authentication code is:</p>
                    <div style='font-size: 28px; font-weight: bold; letter-spacing: 4px; padding: 12px 16px; background: #f6eee8; display: inline-block; border-radius: 10px;'>
                        {code}
                    </div>
                    <p>This code is valid for 3 minutes.</p>
                    <p>If you did not try to log in, please ignore this email.</p>
                </div>";

           try
{
    await _emailService.SendEmailAsync(
        user.Email,
        "Eatopia Events Two-Factor Authentication Code",
        htmlBody);

    _logger.LogInformation("Two-factor authentication code sent to user email.");

    return RedirectToPage("./VerifyTwoFactor");
}
catch (Exception ex)
{
    _logger.LogError(ex, "Two-factor authentication email could not be sent. Login continued without email verification.");

    HttpContext.Session.Remove("TwoFactorUserId");
    HttpContext.Session.Remove("TwoFactorCode");
    HttpContext.Session.Remove("TwoFactorExpiresAtUnix");
    HttpContext.Session.Remove("TwoFactorRememberMe");
    HttpContext.Session.Remove("TwoFactorReturnUrl");

    await _signInManager.SignInAsync(user, Input.RememberMe);

    return await RedirectByRoleAsync(user, returnUrl);
}

        }

        private bool IsEmailTwoFactorConfigured()
        {
            if (string.IsNullOrWhiteSpace(_emailSettings.SmtpServer))
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(_emailSettings.SenderEmail) ||
                _emailSettings.SenderEmail.Contains("YOUR_EMAIL", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(_emailSettings.Username) ||
                _emailSettings.Username.Contains("YOUR_EMAIL", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(_emailSettings.Password) ||
                _emailSettings.Password.Contains("YOUR_GMAIL_APP_PASSWORD", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            return true;
        }

        private async Task<IActionResult> RedirectByRoleAsync(ApplicationUser user, string returnUrl)
        {
            _logger.LogInformation("User logged in after authentication.");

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