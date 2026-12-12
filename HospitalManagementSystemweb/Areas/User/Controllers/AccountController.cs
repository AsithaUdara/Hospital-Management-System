using Dataaccess.Repository.UnitofWork;
using HospitalManagementSystemweb.Dataaccess.Data;
using HospitalManagementSystemweb.Models;
using HospitalManagementSystemweb.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Models.Models.ViewModel;

namespace HospitalManagementSystemweb.Areas.User.Controllers
{
    // SC-A01 / SC-B05: sign-in, registration and sign-out, isolated to the User area.
    [Area("User")]
    [AntiforgeryRecovery]
    public class AccountController : Controller
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IUnitofwork _unitofwork;
        private readonly MyCmsDbContext _db;
        private readonly ILogger<AccountController> _logger;

        public AccountController(
            SignInManager<ApplicationUser> signInManager,
            UserManager<ApplicationUser> userManager,
            IUnitofwork unitofwork,
            MyCmsDbContext db,
            ILogger<AccountController> logger)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _unitofwork = unitofwork;
            _db = db; // only used to clean up a failed registration (see Register)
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
                await EndOtherSessionsAsync(await _userManager.FindByEmailAsync(model.Email));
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
                await EndOtherSessionsAsync(twoFactorUser);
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
                await EndOtherSessionsAsync(twoFactorUser);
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

            // 1. Create the sign-in account (password policy and CommonPasswordValidator apply).
            var user = new ApplicationUser { UserName = model.Email, Email = model.Email };
            var result = await _userManager.CreateAsync(user, model.Password);
            if (!result.Succeeded)
            {
                // SC-A02 (POL-AUTH-06, POL-AUTH-10): never show Identity's "is already taken" text,
                // which would confirm that an account exists for this email. Password-policy errors
                // are still shown as they are.
                // Partial fix only: a successful registration signs the user in, so the two outcomes
                // can still be told apart. Full protection needs email confirmation (Gap 9), where both
                // cases end with the same "check your email" message.
                var duplicate = false;
                foreach (var error in result.Errors)
                {
                    if (error.Code == nameof(IdentityErrorDescriber.DuplicateUserName)
                        || error.Code == nameof(IdentityErrorDescriber.DuplicateEmail))
                    {
                        duplicate = true;
                        continue;
                    }
                    ModelState.AddModelError(string.Empty, error.Description);
                }
                if (duplicate)
                {
                    // Logged without the email address.
                    _logger.LogInformation("Registration refused: an account already exists for the submitted email.");
                    ModelState.AddModelError(string.Empty,
                        "We could not create an account with these details. If you already have an account, please log in.");
                }
                return View(model);
            }

            // 2. Create the patient record and link it to the account (Document 01 section 8.4).
            //    If this fails, remove the new account so nothing half-created is left behind.
            var patient = new Patient
            {
                Name = model.Name.Trim(),
                Age = model.Age!.Value,
                Gender = model.Gender.Trim(),
                Phone = model.Phone.Trim(),
                Address = model.Address.Trim(),
                BloodGroup = model.BloodGroup.Trim(),
                EmergencyContact = model.EmergencyContact.Trim()
            };
            try
            {
                _unitofwork.PatientR.Add(patient);
                _unitofwork.Save();

                user.PatientId = patient.Id;
                var linkResult = await _userManager.UpdateAsync(user);
                if (!linkResult.Succeeded)
                {
                    throw new InvalidOperationException("Could not link the patient record to the account.");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Registration failed while creating the patient record for {UserId}; rolling back.", user.Id);

                // Identity and the unit of work share one DbContext: clear the link and stop
                // tracking the failed patient so deleting the user does not try to save it again.
                user.PatientId = null;
                var entry = _db.Entry(patient);
                if (entry.State == EntityState.Added)
                {
                    entry.State = EntityState.Detached;
                }
                else if (entry.State != EntityState.Detached)
                {
                    _unitofwork.PatientR.remove(patient);
                    _unitofwork.Save();
                }
                await _userManager.DeleteAsync(user);

                ModelState.AddModelError(string.Empty, "We could not create your account right now. Please try again.");
                return View(model);
            }

            // 3. Self-registered accounts are always patients. The form cannot choose a role.
            await _userManager.AddToRoleAsync(user, AppRoles.Patient);
            _logger.LogInformation("New patient account registered: {UserId} linked to patient {PatientId}", user.Id, patient.Id);

            // 4. Sign in last, so the cookie already carries the role and the patient_id claim.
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

        // SC-A02 (POL-AUTH-04): change password. Signed-in users only (default-deny fallback policy).
        [HttpGet]
        public async Task<IActionResult> ChangePassword()
        {
            await SetMustChangeNoticeAsync();
            return View(new ChangePasswordVM());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangePasswordVM model)
        {
            if (!ModelState.IsValid)
            {
                await SetMustChangeNoticeAsync();
                return View(model);
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Challenge();
            }

            // ChangePasswordAsync checks the current password and runs the full password policy,
            // including CommonPasswordValidator, on the new one. It also changes the security stamp.
            var result = await _userManager.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);
            if (!result.Succeeded)
            {
                // SC-A02 (POL-AUTH-05): a wrong current password counts as a failed sign-in, so
                // someone using a stolen session cannot guess the password here without limit.
                // On the 5th failure the account locks and every session, this one included, ends.
                if (result.Errors.Any(e => e.Code == nameof(IdentityErrorDescriber.PasswordMismatch)))
                {
                    await _userManager.AccessFailedAsync(user);
                    if (await _userManager.IsLockedOutAsync(user))
                    {
                        _logger.LogWarning("User {UserId} locked out after wrong current passwords on Change password.", user.Id);
                        await EndOtherSessionsAsync(user);
                        await _signInManager.SignOutAsync();
                        TempData["error"] = "Your account has been locked for 15 minutes after too many failed attempts.";
                        return RedirectToAction(nameof(Login));
                    }
                }

                foreach (var error in result.Errors)
                {
                    // One generic message for a wrong current password; policy errors are shown as they are.
                    var message = error.Code == nameof(IdentityErrorDescriber.PasswordMismatch)
                        ? "The current password is not correct."
                        : error.Description;
                    ModelState.AddModelError(string.Empty, message);
                }
                await SetMustChangeNoticeAsync();
                return View(model);
            }

            // The current password was correct: clear earlier failed attempts.
            await _userManager.ResetAccessFailedCountAsync(user);

            // SC-A02 (POL-AUTH-10): the forced first change is done; lift the requirement.
            var mustChangeClaims = (await _userManager.GetClaimsAsync(user))
                .Where(c => c.Type == AppClaims.MustChangePassword).ToList();
            if (mustChangeClaims.Count > 0)
            {
                await _userManager.RemoveClaimsAsync(user, mustChangeClaims);
            }

            // The security stamp changed, so every other session for this account ends on its next
            // request (per-request stamp check). Re-issue this browser's cookie with the new stamp
            // so it stays signed in. RefreshSignInAsync cannot be used here: it re-validates the
            // current cookie first, sees the old stamp and signs the user out instead.
            // Keep how the user signed in (amr = pwd or mfa) from the current, still-valid principal.
            var amr = User.FindFirst("amr")?.Value ?? "pwd";
            await _signInManager.SignInWithClaimsAsync(user, isPersistent: false,
                new[] { new System.Security.Claims.Claim("amr", amr) });
            _logger.LogInformation("User {UserId} changed their password.", user.Id);

            TempData["success"] = "Your password has been changed.";
            return RedirectToAction(nameof(HomeController.Index), "Home", new { area = "User" });
        }

        // SC-A04 (POL-AUTH-09): when an account is locked out, end every session already open
        // for it. Rotating the security stamp makes those cookies fail the per-request stamp check.
        // The caller still shows the same generic message, so nothing reveals that the account
        // exists or is locked.
        private async Task EndOtherSessionsAsync(ApplicationUser? user)
        {
            if (user == null)
            {
                return;
            }
            await _userManager.UpdateSecurityStampAsync(user);
            _logger.LogWarning("Lockout: existing sessions ended for user {UserId}.", user.Id);
        }

        // Shows a banner on Change password while the account must replace its seeded password.
        private async Task SetMustChangeNoticeAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user != null && (await _userManager.GetClaimsAsync(user)).Any(c => c.Type == AppClaims.MustChangePassword))
            {
                ViewData["MustChangeNotice"] =
                    "Your password was set by an administrator. Choose a new password to continue.";
            }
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
