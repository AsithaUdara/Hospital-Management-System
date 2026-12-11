using HospitalManagementSystemweb.Dataaccess.Data;
using Microsoft.AspNetCore.Identity;

namespace HospitalManagementSystemweb.Security
{
    // SC-A02: rejects very common passwords and passwords that contain the user's email name.
    // Local list only, no online lookup. Runs in addition to Identity's length/complexity rules.
    public class CommonPasswordValidator : IPasswordValidator<ApplicationUser>
    {
        private static readonly HashSet<string> CommonPasswords = new(StringComparer.OrdinalIgnoreCase)
        {
            "Password123!", "Password@123", "Password1234!", "P@ssw0rd1234", "P@ssword1234",
            "Admin@123456", "Admin123456!", "Administrator1!",
            "Welcome@2024", "Welcome@2025", "Welcome@2026", "Welcome123!!",
            "Qwerty@12345", "Qwerty123456!", "Abc@12345678", "Abcd@1234567",
            "Letmein@1234", "Changeme@123", "Hospital@123", "Iloveyou@123",
            "123456789Aa!", "1q2w3e4r5T!", "Summer@20244", "Winter@20244"
        };

        public Task<IdentityResult> ValidateAsync(UserManager<ApplicationUser> manager, ApplicationUser user, string? password)
        {
            if (string.IsNullOrEmpty(password))
            {
                return Task.FromResult(IdentityResult.Success);
            }

            var errors = new List<IdentityError>();

            if (CommonPasswords.Contains(password))
            {
                errors.Add(new IdentityError
                {
                    Code = "CommonPassword",
                    Description = "This password is too common. Choose a less predictable password."
                });
            }

            var emailName = (user.Email ?? user.UserName ?? string.Empty).Split('@')[0];
            if (emailName.Length >= 3 && password.Contains(emailName, StringComparison.OrdinalIgnoreCase))
            {
                errors.Add(new IdentityError
                {
                    Code = "PasswordContainsEmail",
                    Description = "The password must not contain your email name."
                });
            }

            return Task.FromResult(errors.Count == 0
                ? IdentityResult.Success
                : IdentityResult.Failed(errors.ToArray()));
        }
    }
}
