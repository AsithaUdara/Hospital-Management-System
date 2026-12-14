using System.ComponentModel.DataAnnotations;

namespace Models.Models.ViewModel.Input
{
    // SC-INP-E01: Allow only permitted patient input fields.
    public class PatientInputVM
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Name")]
        public string Name { get; set; } = string.Empty;

        [Range(1, 200)]
        public int Age { get; set; }

        [Required]
        public string Gender { get; set; } = string.Empty;

        [Required]
        [StringLength(14, ErrorMessage = "Too long number")]
        public string Phone { get; set; } = string.Empty;

        [Required]
        public string Address { get; set; } = string.Empty;

        [Required]
        [StringLength(3)]
        public string BloodGroup { get; set; } = string.Empty;

        [Required]
        public string EmergencyContact { get; set; } = string.Empty;
    }
}
