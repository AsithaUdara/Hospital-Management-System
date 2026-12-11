using HospitalManagementSystemweb.Dataaccess.Data;
using HospitalManagementSystemweb.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Models.Models.ViewModel;

namespace HospitalManagementSystemweb.Areas.User.Controllers
{
    // SC-A01: sign-in, registration and sign-out.
    public class AccountController : Controller
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<AccountController> _logger;

        public AccountController(
            SignInManager<ApplicationUser> signInManager,
            UserManager<ApplicationUser> userManager,
            ILogger<AccountController> logger)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _logger = logger;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Login(string? returnUrl = null)
        {
            // Already signed in: skip the form and go to the requested page or the role's landing page.
            if (User.Identity?.IsAuthenticated == true)
            {
                return await RedirectAfterSignInAsync(await _userManager.GetUserAsync(User), returnUrl);
            }

            ViewData["ReturnUrl"] = returnUrl;

            // Explain why the user landed here after the default-deny policy redirected them.
            // Only fixed text is shown; the raw returnUrl is never echoed into the page.
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                var notice = $"Please log in to view {DescribeProtectedPage(returnUrl)}.";
                ViewData["LoginNotice"] = notice;
                TempData["info"] = notice;
            }
            return View(new LoginVM());
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginVM model, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await _signInManager.PasswordSignInAsync(
                model.Email, model.Password, isPersistent: false, lockoutOnFailure: true);

            if (result.Succeeded)
            {
                TempData["success"] = "Welcome back!";
                return await RedirectAfterSignInAsync(await _userManager.FindByEmailAsync(model.Email), returnUrl);
            }

            // SC-A03: password was correct and the account has an authenticator app;
            // ask for the 6-digit code before signing in.
            if (result.RequiresTwoFactor)
            {
                return RedirectToAction(nameof(LoginWith2fa), new { returnUrl });
            }

            // SC-A02: wrong password, unknown email, locked out or not allowed
            // all get the same message, so the response does not reveal whether the account
            // exists or is locked. The lockout is only recorded in the server log.
            if (result.IsLockedOut)
            {
                _logger.LogWarning("Sign-in refused: account is locked out.");
            }
            ModelState.AddModelError(string.Empty, "Invalid login attempt.");
            return View(model);
        }

        // SC-A03: second sign-in step. Only reachable after a correct password
        // (Identity keeps a short-lived two-factor cookie for that user).
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> LoginWith2fa(string? returnUrl = null)
        {
            if (await _signInManager.GetTwoFactorAuthenticationUserAsync() == null)
            {
                return RedirectToAction(nameof(Login));
            }
            ViewData["ReturnUrl"] = returnUrl;
            return View(new LoginWith2faVM());
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LoginWith2fa(LoginWith2faVM model, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            if (await _signInManager.GetTwoFactorAuthenticationUserAsync() == null)
            {
                return RedirectToAction(nameof(Login));
            }
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var twoFactorUser = await _signInManager.GetTwoFactorAuthenticationUserAsync();
            var code = model.TwoFactorCode.Replace(" ", string.Empty).Replace("-", string.Empty);
            // Failed codes count towards the same lockout as failed passwords (SC-A02).
            var result = await _signInManager.TwoFactorAuthenticatorSignInAsync(
                code, isPersistent: false, rememberClient: false);

            if (result.Succeeded)
            {
                TempData["success"] = "Welcome back!";
                return await RedirectAfterSignInAsync(twoFactorUser, returnUrl);
            }
            if (result.IsLockedOut)
            {
                _logger.LogWarning("Two-factor sign-in refused: account is locked out.");
            }
            ModelState.AddModelError(string.Empty, "Invalid authenticator code.");
            return View(model);
        }

        // SC-A03: fallback when the phone is lost; each recovery code works once.
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> LoginWithRecoveryCode(string? returnUrl = null)
        {
            if (await _signInManager.GetTwoFactorAuthenticationUserAsync() == null)
            {
                return RedirectToAction(nameof(Login));
            }
            ViewData["ReturnUrl"] = returnUrl;
            return View(new LoginWithRecoveryCodeVM());
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LoginWithRecoveryCode(LoginWithRecoveryCodeVM model, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            if (await _signInManager.GetTwoFactorAuthenticationUserAsync() == null)
            {
                return RedirectToAction(nameof(Login));
            }
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var twoFactorUser = await _signInManager.GetTwoFactorAuthenticationUserAsync();
            var code = model.RecoveryCode.Replace(" ", string.Empty);
            var result = await _signInManager.TwoFactorRecoveryCodeSignInAsync(code);

            if (result.Succeeded)
            {
                TempData["info"] = "You signed in with a recovery code. That code cannot be used again.";
                return await RedirectAfterSignInAsync(twoFactorUser, returnUrl);
            }
            if (result.IsLockedOut)
            {
                _logger.LogWarning("Recovery-code sign-in refused: account is locked out.");
            }
            ModelState.AddModelError(string.Empty, "Invalid recovery code.");
            return View(model);
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Register()
        {
            return View(new RegisterVM());
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterVM model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = new ApplicationUser { UserName = model.Email, Email = model.Email };
            var result = await _userManager.CreateAsync(user, model.Password);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
                return View(model);
            }

            // Self-registered accounts are always patients. The form cannot choose a role.
            await _userManager.AddToRoleAsync(user, AppRoles.Patient);
            _logger.LogInformation("New patient account registered: {UserId}", user.Id);

            await _signInManager.SignInAsync(user, isPersistent: false);
            TempData["success"] = "Your account has been created.";
            return RedirectToAction(nameof(HomeController.Index), "Home", new { area = "User" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            // SC-A04: rotate the security stamp first, so a copied or stolen copy of the
            // old cookie is rejected on its next request, not just deleted from this browser.
            var user = await _userManager.GetUserAsync(User);
            if (user != null)
            {
                await _userManager.UpdateSecurityStampAsync(user);
            }
            await _signInManager.SignOutAsync();
            TempData["success"] = "You have been signed out.";
            return RedirectToAction(nameof(HomeController.Index), "Home", new { area = "User" });
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult AccessDenied()
        {
            return View();
        }

        // Maps the controller segment of a protected URL (e.g. /User/Appointment/Index)
        // to a fixed, friendly description for the login notice.
        private static string DescribeProtectedPage(string returnUrl)
        {
            var path = returnUrl.Split('?', '#')[0];
            var segments = path.Split('/', StringSplitOptions.RemoveEmptyEntries);
            var controller = segments.Length >= 2 ? segments[1] : string.Empty;

            return controller.ToLowerInvariant() switch
            {
                "appointment" => "your appointments",
                "dashboard" => "the admin dashboard",
                "patient" => "patients",
                "doctors" => "doctors",
                "department" => "departments",
                _ => "this page"
            };
        }

        // After sign-in: go back to the page the user asked for (local URLs only, to prevent
        // open redirects); otherwise to the landing page for their role.
        private async Task<IActionResult> RedirectAfterSignInAsync(ApplicationUser? user, string? returnUrl)
        {
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return LocalRedirect(returnUrl);
            }
            if (user != null && await _userManager.IsInRoleAsync(user, AppRoles.Admin))
            {
                return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
            }
            return RedirectToAction(nameof(HomeController.Index), "Home", new { area = "User" });
        }
    }
}
