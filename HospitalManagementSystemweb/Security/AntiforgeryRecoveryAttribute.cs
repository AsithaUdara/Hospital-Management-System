using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Core.Infrastructure;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace HospitalManagementSystemweb.Security
{
    // SC-A01: sign-in forms must not dead-end on a bare "HTTP 400" page.
    // When an Account form fails its antiforgery check (typically a sign-in page loaded before
    // the sign-in state changed, e.g. in another tab or after a session ended), the request is
    // still rejected - the action never runs - but the user is sent to a fresh login page with
    // a short message instead. Applied to AccountController only; this is not a global
    // antiforgery filter (that is Member E's).
    [AttributeUsage(AttributeTargets.Class)]
    public sealed class AntiforgeryRecoveryAttribute : Attribute, IAlwaysRunResultFilter
    {
        public void OnResultExecuting(ResultExecutingContext context)
        {
            if (context.Result is not IAntiforgeryValidationFailedResult)
            {
                return;
            }

            var services = context.HttpContext.RequestServices;
            services.GetRequiredService<ILoggerFactory>()
                .CreateLogger<AntiforgeryRecoveryAttribute>()
                .LogWarning("Antiforgery validation failed for {Path}; redirecting to a fresh login page.",
                    context.HttpContext.Request.Path);

            var tempData = services.GetRequiredService<ITempDataDictionaryFactory>().GetTempData(context.HttpContext);
            tempData["info"] = "Your session changed. Please try again.";
            // The antiforgery check short-circuits before MVC's TempData save step runs, so save here.
            tempData.Save();

            // No returnUrl: the original request is not replayed.
            context.Result = new RedirectToActionResult("Login", "Account", new { area = "User" });
        }

        public void OnResultExecuted(ResultExecutedContext context)
        {
        }
    }
}
