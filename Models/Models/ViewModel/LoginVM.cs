using System.ComponentModel.DataAnnotations;

namespace Models.Models.ViewModel
{
    // SC-A01: login form. Only these fields are bound from the request.
    public class LoginVM
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Display(Name = "Remember me")]
        public bool RememberMe { get; set; } = false;
    }
}
