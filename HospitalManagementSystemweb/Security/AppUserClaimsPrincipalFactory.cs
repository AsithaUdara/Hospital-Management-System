using HospitalManagementSystemweb.Dataaccess.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using System.Globalization;
using System.Security.Claims;

namespace HospitalManagementSystemweb.Security
{
    // SC-A01 (Document 01 section 8.4): puts a verified patient_id claim into the
    // ClaimsPrincipal at sign-in, taken from ApplicationUser.PatientId in the database
    // (never from the request). Ownership checks (Member B) read it via GetPatientId().
    // The claim is rebuilt whenever the principal is recreated (sign-in, refresh and the
    // per-request security stamp check), so it always matches the database link.
    public class AppUserClaimsPrincipalFactory : UserClaimsPrincipalFactory<ApplicationUser, IdentityRole>
    {
        public AppUserClaimsPrincipalFactory(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            IOptions<IdentityOptions> options)
            : base(userManager, roleManager, options)
        {
        }

        protected override async Task<ClaimsIdentity> GenerateClaimsAsync(ApplicationUser user)
        {
            var identity = await base.GenerateClaimsAsync(user);
            if (user.PatientId.HasValue)
            {
                identity.AddClaim(new Claim(
                    AppClaims.PatientId,
                    user.PatientId.Value.ToString(CultureInfo.InvariantCulture),
                    ClaimValueTypes.Integer32));
            }
            return identity;
        }
    }
}
