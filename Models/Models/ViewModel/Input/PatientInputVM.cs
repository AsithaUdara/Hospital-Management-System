
using System.ComponentModel.DataAnnotations;

namespace Models.Models.ViewModel.Input
{
    // SC-INP-E01: Allow only permitted patient input fields.
    // SC-INP-E03: Enforce server-side input validation.
    public class PatientInputVM
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Patient name is required.")]
        [StringLength(100)]
        [Display(Name = "Name")]
        public string Name { get; set; } = string.Empty;

        [Range(1, 200, ErrorMessage = "Age must be between 1 and 200.")]
        public int Age { get; set; }

        [Required]
        [RegularExpression(@"^(Male|Female|Other)$",
            ErrorMessage = "Select a valid gender.")]
        public string Gender { get; set; } = string.Empty;

        [Required]
        [StringLength(14, MinimumLength = 8)]
        [RegularExpression(@"^\+?[0-9]{8,14}$",
            ErrorMessage = "Enter a valid phone number.")]
        public string Phone { get; set; } = string.Empty;

        [Required]
        [StringLength(500)]
        public string Address { get; set; } = string.Empty;

        [Required]
        [StringLength(3)]
        [RegularExpression(@"^(A|B|AB|O)[+-]$",
            ErrorMessage = "Select a valid blood group.")]
        public string BloodGroup { get; set; } = string.Empty;

        [Required]
        [StringLength(14, MinimumLength = 8)]
        [RegularExpression(@"^\+?[0-9]{8,14}$",
            ErrorMessage = "Enter a valid emergency contact number.")]
        public string EmergencyContact { get; set; } = string.Empty;
    }
}
