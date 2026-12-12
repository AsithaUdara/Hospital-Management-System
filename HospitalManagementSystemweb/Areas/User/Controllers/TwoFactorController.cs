using HospitalManagementSystemweb.Dataaccess.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Models.Models.ViewModel;
using QRCoder;
using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;

namespace HospitalManagementSystemweb.Areas.User.Controllers
{
    // SC-A03 / SC-B05: TOTP authenticator set-up for the signed-in user, isolated to the User area.
    // Required for Admins (see RequireAdminTwoFactorFilter), optional for patients.
    // Protected by the default-deny fallback policy (signed-in users only).
    [Area("User")]
    public class TwoFactorController : Controller
    {
        private const string Issuer = "SIMS HMS";
        private const int RecoveryCodeCount = 10;

        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly ILogger<TwoFactorController> _logger;

        public TwoFactorController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            ILogger<TwoFactorController> logger)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> EnableAuthenticator()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Challenge();
            }

            if (await _userManager.GetTwoFactorEnabledAsync(user))
            {
                ViewData["AlreadyEnabled"] = true;
                return View(new EnableAuthenticatorVM());
            }

            return View(await BuildModelAsync(user));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EnableAuthenticator(EnableAuthenticatorVM model)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Challenge();
            }

            if (!ModelState.IsValid)
            {
                return View(await BuildModelAsync(user, model.Code));
            }

            var code = model.Code.Replace(" ", string.Empty).Replace("-", string.Empty);
            var valid = await _userManager.VerifyTwoFactorTokenAsync(
                user, _userManager.Options.Tokens.AuthenticatorTokenProvider, code);

            if (!valid)
            {
                ModelState.AddModelError(nameof(model.Code), "The code is not valid. Check the time on your phone and try again.");
                return View(await BuildModelAsync(user, model.Code));
            }

            await _userManager.SetTwoFactorEnabledAsync(user, true);
            var recoveryCodes = await _userManager.GenerateNewTwoFactorRecoveryCodesAsync(user, RecoveryCodeCount);
            _logger.LogInformation("User {UserId} enabled authenticator two-factor sign-in.", user.Id);

            // Enabling 2FA changes the security stamp, which would end this session on the next
            // request. The user has just proved the TOTP code, so re-issue the cookie as an
            // MFA sign-in (amr = mfa) with the new stamp.
            await _signInManager.SignInWithClaimsAsync(user, isPersistent: false,
                new[] { new Claim("amr", "mfa") });

            TempData["success"] = "Two-factor sign-in is now enabled.";
            return View("RecoveryCodes", recoveryCodes?.ToArray() ?? Array.Empty<string>());
        }

        private async Task<EnableAuthenticatorVM> BuildModelAsync(ApplicationUser user, string? code = null)
        {
            var key = await _userManager.GetAuthenticatorKeyAsync(user);
            if (string.IsNullOrEmpty(key))
            {
                await _userManager.ResetAuthenticatorKeyAsync(user);
                key = await _userManager.GetAuthenticatorKeyAsync(user);

                // ResetAuthenticatorKeyAsync also rotates the security stamp. With the per-request
                // stamp check (SC-A04) that would end this session, so the "Verify" POST would be
                // sent to the login page and set-up would have to be done twice. Re-issue this
                // browser's cookie with the new stamp, keeping how the user signed in (amr).
                var amr = User.FindFirst("amr")?.Value ?? "pwd";
                await _signInManager.SignInWithClaimsAsync(user, isPersistent: false,
                    new[] { new Claim("amr", amr) });
            }

            var email = await _userManager.GetEmailAsync(user) ?? user.UserName ?? "user";
            var uri = string.Format(
                "otpauth://totp/{0}:{1}?secret={2}&issuer={0}&digits=6",
                UrlEncoder.Default.Encode(Issuer),
                UrlEncoder.Default.Encode(email),
                key);

            return new EnableAuthenticatorVM
            {
                SharedKey = FormatKey(key!),
                AuthenticatorUri = uri,
                QrCodeSvg = BuildQrSvg(uri),
                Code = code ?? string.Empty
            };
        }

        // Groups the key in blocks of 4 so it is easier to type into an app.
        private static string FormatKey(string unformattedKey)
        {
            var result = new StringBuilder();
            for (var i = 0; i < unformattedKey.Length; i += 4)
            {
                if (i > 0)
                {
                    result.Append(' ');
                }
                result.Append(unformattedKey.AsSpan(i, Math.Min(4, unformattedKey.Length - i)));
            }
            return result.ToString().ToLowerInvariant();
        }

        // QR code rendered on the server as SVG (no CDN, no inline script).
        private static string BuildQrSvg(string uri)
        {
            using var generator = new QRCodeGenerator();
            using var data = generator.CreateQrCode(uri, QRCodeGenerator.ECCLevel.Q);
            var svg = new SvgQRCode(data);
            return svg.GetGraphic(5);
        }
    }
}
