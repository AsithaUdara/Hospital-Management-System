using System.ComponentModel.DataAnnotations;

namespace Models.Models.ViewModel
{
    // SC-A01: self-registration form. It creates the sign-in account and the linked patient record.
    // There is deliberately no Role, Id or PatientId field: new accounts always get the Patient
    // role and the patient link is set on the server, never from the request.
    // Patient fields mirror Models/Patient.cs (all columns are NOT NULL in the database).
    public class RegisterVM
    {
        // Account
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "Confirm password")]
        [Compare(nameof(Password), ErrorMessage = "The passwords do not match.")]
        public string ConfirmPassword { get; set; } = string.Empty;

        // Patient details
        [Required]
        [Display(Name = "Full name")]
        public string Name { get; set; } = string.Empty;

        [Required]
        [Range(1, 200)]
        public int? Age { get; set; }

        [Required]
        public string Gender { get; set; } = string.Empty;

        [Required]
        [StringLength(14, ErrorMessage = "Too long number")]
        [Phone]
        public string Phone { get; set; } = string.Empty;

        [Required]
        public string Address { get; set; } = string.Empty;

        [Required]
        [StringLength(3)]
        [Display(Name = "Blood group")]
        public string BloodGroup { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Emergency contact")]
        public string EmergencyContact { get; set; } = string.Empty;
    }
}
