using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Models.Models.ViewModel.Input
{
    // SC-INP-E01: Common permitted appointment input fields.
    public class AppointmentInputVM
    {
        public int Id { get; set; }

        public int DoctorId { get; set; }

        [Required]
        public DateOnly Date { get; set; }

        [Required]
        public TimeOnly Time { get; set; }

        [Required]
        public int Number { get; set; }
    }

    // Additional fields used only for authorized Admin operations.
    public class AdminAppointmentInputVM : AppointmentInputVM
    {
        public int PatientId { get; set; }

        [Required(ErrorMessage = "Status is required")]
        public string Status { get; set; } = string.Empty;
    }

    // Dedicated form model without EF database entities.
    public class AppointmentFormVM
    {
        public AdminAppointmentInputVM appointment { get; set; }
            = new AdminAppointmentInputVM();

        [BindNever]
        [ValidateNever]
        public IEnumerable<SelectListItem> doctorsSL { get; set; }
            = Enumerable.Empty<SelectListItem>();

        [BindNever]
        [ValidateNever]
        public IEnumerable<SelectListItem> patientsSL { get; set; }
            = Enumerable.Empty<SelectListItem>();
    }

    // Delete requests require only the appointment identifier.
    public class AppointmentDeleteInputVM
    {
        public int Id { get; set; }
    }
}