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
        public IActionResult Login(string? returnUrl = null)
        {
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
                return RedirectToLocal(returnUrl);
            }

            // SC-A02: wrong password, unknown email, locked out, not allowed or 2FA required
            // all get the same message, so the response does not reveal whether the account
            // exists or is locked. The lockout is only recorded in the server log.
            if (result.IsLockedOut)
            {
                _logger.LogWarning("Sign-in refused: account is locked out.");
            }
            ModelState.AddModelError(string.Empty, "Invalid login attempt.");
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

        private IActionResult RedirectToLocal(string? returnUrl)
        {
            // Only follow local URLs, to prevent open redirects.
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return LocalRedirect(returnUrl);
            }
            return RedirectToAction(nameof(HomeController.Index), "Home", new { area = "User" });
        }
    }
}
