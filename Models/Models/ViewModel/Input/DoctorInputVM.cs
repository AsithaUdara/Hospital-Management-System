using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace Models.Models.ViewModel.Input
{
    // SC-INP-E01: Allow only permitted doctor input fields.
    public class DoctorInputVM
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string Specialization { get; set; } = string.Empty;

        [Required]
        [MinLength(8), MaxLength(14)]
        public string Phone { get; set; } = string.Empty;

        [Required]
        public string Email { get; set; } = string.Empty;

        [Required]
        [DisplayName("Consultation Fee")]
        public decimal AppointmentFee { get; set; }

        [Required]
        [DisplayName("Experience")]
        public int YearsofExperience { get; set; }

        public int DepartmentId { get; set; }
    }
}
