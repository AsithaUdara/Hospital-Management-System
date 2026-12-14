using System.ComponentModel.DataAnnotations;
using System.ComponentModel;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Models.Models.Validation;

namespace Models.Models.ViewModel.Input
{
    // SC-INP-E01: Allow only permitted doctor input fields.
    // SC-INP-E03: Enforce server-side input validation.
    public class DoctorInputVM : IValidatableObject
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Doctor name is required.")]
        [StringLength(100, ErrorMessage = "Doctor name cannot exceed 100 characters.")]
        [ServerRegex(@"\A(?=.*\p{L})[\p{L}\p{M} .'’\-]+\z",
            ErrorMessage = "Doctor name must not contain numbers or invalid special characters.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Specialization is required.")]
        [StringLength(100, ErrorMessage = "Specialization cannot exceed 100 characters.")]
        [ServerRegex(@"\A(?=.*\p{L})[\p{L}\p{M}0-9 .,'’&()/\-]+\z",
            ErrorMessage = "Enter a valid specialization.")]
        public string Specialization { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone number is required.")]
        [StringLength(14, MinimumLength = 8,
            ErrorMessage = "Phone number must contain between 8 and 14 characters.")]
        [RegularExpression(@"^\+?[0-9]{8,14}$",
            ErrorMessage = "Enter a valid phone number.")]
        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Enter a valid email address.")]
        [StringLength(254)]
        [RegularExpression(@"^[^@\s]+@[^@\s.]+(?:\.[^@\s.]+)+$",
            ErrorMessage = "Enter a valid email address.")]
        public string Email { get; set; } = string.Empty;

        [BindRequired]
        [Range(typeof(decimal), "0", "9999999999999999.99",
            ErrorMessage = "Enter a valid non-negative consultation fee.")]
        [DisplayName("Consultation Fee")]
        public decimal AppointmentFee { get; set; }

        [BindRequired]
        [Range(0, 100,
            ErrorMessage = "Experience must be between 0 and 100 years.")]
        [DisplayName("Experience")]
        public int YearsofExperience { get; set; }

        [Range(1, int.MaxValue,
            ErrorMessage = "Select a valid department.")]
        public int DepartmentId { get; set; }

        public IEnumerable<ValidationResult> Validate(
            ValidationContext validationContext)
        {
            if (decimal.Round(AppointmentFee, 2) != AppointmentFee)
            {
                yield return new ValidationResult(
                    "Consultation fee cannot contain more than two decimal places.",
                    new[] { nameof(AppointmentFee) });
            }
        }
    }
}