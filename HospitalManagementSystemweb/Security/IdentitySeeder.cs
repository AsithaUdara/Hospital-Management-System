using HospitalManagementSystemweb.Dataaccess.Data;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace HospitalManagementSystemweb.Security
{
    // SC-A01: creates the Admin, Doctor, Receptionist and Patient roles and, if configured, one test admin.
    // The admin credentials come only from configuration (environment variables
    // SeedAdmin__Email / SeedAdmin__Password now, user-secrets later). Never from source code.
    public static class IdentitySeeder
    {
        public static async Task SeedAsync(IServiceProvider services)
        {
            using var scope = services.CreateScope();
            var provider = scope.ServiceProvider;
            var roleManager = provider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = provider.GetRequiredService<UserManager<ApplicationUser>>();
            var config = provider.GetRequiredService<IConfiguration>();
            var logger = provider.GetRequiredService<ILoggerFactory>().CreateLogger(typeof(IdentitySeeder));

            // Create all four Policy B.2 roles if missing. No Doctor or Receptionist
            // accounts are created here (staff-account creation is out of scope).
            foreach (var role in AppRoles.All)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    var roleResult = await roleManager.CreateAsync(new IdentityRole(role));
                    if (!roleResult.Succeeded)
                    {
                        logger.LogError("Could not create role {Role}: {Errors}", role,
                            string.Join("; ", roleResult.Errors.Select(e => e.Description)));
                    }
                }
            }

            var email = config["SeedAdmin:Email"];
            var password = config["SeedAdmin:Password"];
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                logger.LogWarning("SeedAdmin:Email or SeedAdmin:Password is not configured; skipping admin seeding.");
                return;
            }

            var admin = await userManager.FindByEmailAsync(email);
            if (admin == null)
            {
                admin = new ApplicationUser { UserName = email, Email = email, EmailConfirmed = true };
                var createResult = await userManager.CreateAsync(admin, password);
                if (!createResult.Succeeded)
                {
                    // Log the validation messages only, never the password itself.
                    logger.LogError("Could not create seed admin: {Errors}",
                        string.Join("; ", createResult.Errors.Select(e => e.Description)));
                    return;
                }
                // POL-AUTH-10: the seeded password came from configuration, so the admin must
                // replace it at first sign-in (enforced by RequirePasswordChangeFilter).
                await userManager.AddClaimAsync(admin, new Claim(AppClaims.MustChangePassword, "true"));
                logger.LogInformation("Seed admin account created; password change required at first sign-in.");
            }

            if (!await userManager.IsInRoleAsync(admin, AppRoles.Admin))
            {
                await userManager.AddToRoleAsync(admin, AppRoles.Admin);
                // SC-A04 (POL-AUTH-09): a role change ends the account's existing sessions, so the
                // new role only takes effect through a fresh sign-in.
                await userManager.UpdateSecurityStampAsync(admin);
                logger.LogInformation("Admin role added to an existing account; its sessions were ended.");
            }
        }
    }
}
