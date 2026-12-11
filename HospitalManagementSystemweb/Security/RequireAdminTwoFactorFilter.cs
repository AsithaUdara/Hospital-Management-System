using HospitalManagementSystemweb.Dataaccess.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace HospitalManagementSystemweb.Security
{
    // SC-A03: administrators must have authenticator (TOTP) sign-in enabled.
    // A signed-in Admin without it is sent to the set-up page for every request,
    // except the pages needed to set it up or to sign out.
    // Once enabled, every Admin password sign-in also requires the 6-digit code.
    public class RequireAdminTwoFactorFilter : IAsyncActionFilter
    {
        // Controllers an Admin may still use before 2FA is set up.
        private static readonly HashSet<string> AllowedControllers =
            new(StringComparer.OrdinalIgnoreCase) { "Account", "TwoFactor" };

        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ITempDataDictionaryFactory _tempDataFactory;

        public RequireAdminTwoFactorFilter(
            UserManager<ApplicationUser> userManager,
            ITempDataDictionaryFactory tempDataFactory)
        {
            _userManager = userManager;
            _tempDataFactory = tempDataFactory;
        }

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var principal = context.HttpContext.User;
            var controller = (context.ActionDescriptor as ControllerActionDescriptor)?.ControllerName ?? string.Empty;
            var isErrorPage = controller.Equals("Home", StringComparison.OrdinalIgnoreCase)
                && (context.ActionDescriptor as ControllerActionDescriptor)?.ActionName == "Error";

            if (principal.Identity?.IsAuthenticated == true
                && principal.IsInRole(AppRoles.Admin)
                && !AllowedControllers.Contains(controller)
                && !isErrorPage)
            {
                var user = await _userManager.GetUserAsync(principal);
                if (user != null && !await _userManager.GetTwoFactorEnabledAsync(user))
                {
                    var tempData = _tempDataFactory.GetTempData(context.HttpContext);
                    tempData["info"] = "Administrators must set up two-factor sign-in before continuing.";
                    context.Result = new RedirectToActionResult(
                        "EnableAuthenticator", "TwoFactor", new { area = "User" });
                    return;
                }
            }

            await next();
        }
    }
}
