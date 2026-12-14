using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Models.Models.Validation;

namespace Models.Models.ViewModel.Input
{
    // SC-INP-E01: Allow only permitted patient input fields.
    // SC-INP-E03: Enforce server-side input validation.
    public class PatientInputVM
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Patient name is required.")]
        [StringLength(100, ErrorMessage = "Patient name cannot exceed 100 characters.")]
        [ServerRegex(@"\A(?=.*\p{L})[\p{L}\p{M} .'’\-]+\z",
            ErrorMessage = "Patient name must not contain numbers or invalid special characters.")]
        [Display(Name = "Name")]
        public string Name { get; set; } = string.Empty;

        [BindRequired]
        [Range(1, 200, ErrorMessage = "Age must be between 1 and 200.")]
        public int Age { get; set; }

        [Required(ErrorMessage = "Gender is required.")]
        [RegularExpression(@"^(Male|Female|Other)$",
            ErrorMessage = "Select a valid gender.")]
        public string Gender { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone number is required.")]
        [StringLength(14, MinimumLength = 8)]
        [RegularExpression(@"^\+?[0-9]{8,14}$",
            ErrorMessage = "Enter a valid phone number.")]
        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Address is required.")]
        [StringLength(500, ErrorMessage = "Address cannot exceed 500 characters.")]
        [ServerRegex(@"\A(?=[\s\S]*[\p{L}0-9])[\p{L}\p{M}0-9 .,'’/#&():\-\r\n]+\z",
            ErrorMessage = "Enter a valid address.")]
        public string Address { get; set; } = string.Empty;

        [Required(ErrorMessage = "Blood group is required.")]
        [StringLength(3)]
        [RegularExpression(@"^(A|B|AB|O)[+-]$",
            ErrorMessage = "Select a valid blood group.")]
        public string BloodGroup { get; set; } = string.Empty;

        [Required(ErrorMessage = "Emergency contact is required.")]
        [StringLength(14, MinimumLength = 8)]
        [RegularExpression(@"^\+?[0-9]{8,14}$",
            ErrorMessage = "Enter a valid emergency contact number.")]
        public string EmergencyContact { get; set; } = string.Empty;
    }
}