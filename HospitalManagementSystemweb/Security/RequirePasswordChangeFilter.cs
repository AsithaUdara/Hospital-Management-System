using HospitalManagementSystemweb.Dataaccess.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace HospitalManagementSystemweb.Security
{
    // SC-A02 (POL-AUTH-10): a signed-in user whose account carries the must_change_password
    // claim (the seeded admin) is sent to Change password on every request until they change it.
    // The claim is read from the database (AspNetUserClaims), not only from the cookie.
    // Registered before RequireAdminTwoFactorFilter, so the order is: change the seeded
    // password first, then set up two-factor sign-in.
    public class RequirePasswordChangeFilter : IAsyncActionFilter
    {
        // Actions still allowed while the claim is present.
        private static readonly HashSet<string> AllowedAccountActions =
            new(StringComparer.OrdinalIgnoreCase) { "ChangePassword", "Logout", "AccessDenied" };

        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ITempDataDictionaryFactory _tempDataFactory;

        public RequirePasswordChangeFilter(
            UserManager<ApplicationUser> userManager,
            ITempDataDictionaryFactory tempDataFactory)
        {
            _userManager = userManager;
            _tempDataFactory = tempDataFactory;
        }

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var principal = context.HttpContext.User;
            if (principal.Identity?.IsAuthenticated != true || IsAllowed(context.ActionDescriptor))
            {
                await next();
                return;
            }

            var user = await _userManager.GetUserAsync(principal);
            if (user != null)
            {
                var claims = await _userManager.GetClaimsAsync(user);
                if (claims.Any(c => c.Type == AppClaims.MustChangePassword))
                {
                    var tempData = _tempDataFactory.GetTempData(context.HttpContext);
                    tempData["info"] = "Please choose a new password before continuing.";
                    context.Result = new RedirectToActionResult(
                        "ChangePassword", "Account", new { area = "User" });
                    return;
                }
            }

            await next();
        }

        private static bool IsAllowed(Microsoft.AspNetCore.Mvc.Abstractions.ActionDescriptor descriptor)
        {
            if (descriptor is not ControllerActionDescriptor action)
            {
                return false;
            }
            if (action.ControllerName.Equals("Account", StringComparison.OrdinalIgnoreCase))
            {
                return AllowedAccountActions.Contains(action.ActionName);
            }
            return action.ControllerName.Equals("Home", StringComparison.OrdinalIgnoreCase)
                && action.ActionName.Equals("Error", StringComparison.OrdinalIgnoreCase);
        }
    }
}
