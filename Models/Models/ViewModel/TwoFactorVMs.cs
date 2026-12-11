using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace Models.Models.ViewModel
{
    // SC-A03: set up an authenticator app (TOTP).
    public class EnableAuthenticatorVM
    {
        [ValidateNever]
        public string SharedKey { get; set; } = string.Empty;

        [ValidateNever]
        public string AuthenticatorUri { get; set; } = string.Empty;

        // Server-generated SVG markup of the QR code (built from AuthenticatorUri, never user input).
        [ValidateNever]
        public string QrCodeSvg { get; set; } = string.Empty;

        [Required]
        [StringLength(7, MinimumLength = 6, ErrorMessage = "Enter the 6-digit code from your app.")]
        [DataType(DataType.Text)]
        [Display(Name = "Verification code")]
        public string Code { get; set; } = string.Empty;
    }

    // SC-A03: second step of sign-in, the 6-digit code from the authenticator app.
    public class LoginWith2faVM
    {
        [Required]
        [StringLength(7, MinimumLength = 6, ErrorMessage = "Enter the 6-digit code from your app.")]
        [DataType(DataType.Text)]
        [Display(Name = "Authenticator code")]
        public string TwoFactorCode { get; set; } = string.Empty;
    }

    // SC-A03: fallback sign-in with a one-time recovery code (lost phone).
    public class LoginWithRecoveryCodeVM
    {
        [Required]
        [DataType(DataType.Text)]
        [Display(Name = "Recovery code")]
        public string RecoveryCode { get; set; } = string.Empty;
    }
}
