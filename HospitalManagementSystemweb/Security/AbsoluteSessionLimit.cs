using System.Globalization;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;

namespace HospitalManagementSystemweb.Security
{
    // SC-A04: absolute session lifetime on top of the 30-minute sliding (idle) timeout.
    // The sliding timeout alone lets a session (or a stolen cookie) live for as long as it is
    // used. Here the sign-in time is stored in the cookie as the auth_time claim, and the
    // cookie is rejected once MaxLifetime has passed since sign-in, however active it is.
    public static class AbsoluteSessionLimit
    {
        public static readonly TimeSpan MaxLifetime = TimeSpan.FromHours(8);

        // CookieAuthenticationEvents.OnSigningIn: stamp the sign-in time. When the cookie is
        // re-issued for the same user (password change, 2FA set-up), keep the original time,
        // so a re-issue never extends the session.
        public static Task OnSigningIn(CookieSigningInContext context)
        {
            if (context.Principal?.Identity is not ClaimsIdentity identity)
            {
                return Task.CompletedTask;
            }

            foreach (var old in identity.FindAll(AppClaims.AuthTime).ToList())
            {
                identity.RemoveClaim(old);
            }

            var current = context.HttpContext.User;
            var sameUser = current.Identity?.IsAuthenticated == true
                && current.FindFirstValue(ClaimTypes.NameIdentifier) == identity.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var existing = sameUser ? current.FindFirst(AppClaims.AuthTime)?.Value : null;

            var value = existing ?? DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(CultureInfo.InvariantCulture);
            identity.AddClaim(new Claim(AppClaims.AuthTime, value, ClaimValueTypes.Integer64));
            return Task.CompletedTask;
        }

        // Runs before the security stamp check. A cookie without auth_time (issued before this
        // check existed) or older than MaxLifetime is rejected and deleted.
        public static async Task<bool> RejectIfExpiredAsync(CookieValidatePrincipalContext context)
        {
            var raw = context.Principal?.FindFirst(AppClaims.AuthTime)?.Value;
            var valid = long.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out var seconds)
                && DateTimeOffset.UtcNow - DateTimeOffset.FromUnixTimeSeconds(seconds) < MaxLifetime;

            if (valid)
            {
                return false;
            }

            context.RejectPrincipal();
            await context.HttpContext.SignOutAsync(IdentityConstants.ApplicationScheme);
            return true;
        }

        // SecurityStampValidatorOptions.OnRefreshingPrincipal: the stamp validator rebuilds the
        // principal from the database on every request, which drops claims added at sign-in.
        // Carry auth_time (and amr, so an MFA sign-in stays marked as MFA) into the new principal.
        public static Task CopySignInClaims(SecurityStampRefreshingPrincipalContext context)
        {
            if (context.NewPrincipal?.Identity is ClaimsIdentity newIdentity && context.CurrentPrincipal != null)
            {
                foreach (var type in new[] { AppClaims.AuthTime, "amr" })
                {
                    var claim = context.CurrentPrincipal.FindFirst(type);
                    if (claim != null && !newIdentity.HasClaim(c => c.Type == type))
                    {
                        newIdentity.AddClaim(new Claim(type, claim.Value, claim.ValueType));
                    }
                }
            }

            return Task.CompletedTask;
        }
    }
}
