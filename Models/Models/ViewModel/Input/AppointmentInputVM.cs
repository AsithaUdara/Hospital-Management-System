
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Models.Models.ViewModel.Input
{
    // SC-INP-E01: Common permitted appointment input fields.
    // SC-INP-E03: Enforce server-side input validation.
    public class AppointmentInputVM
    {
        public int Id { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Select a valid doctor.")]
        public int DoctorId { get; set; }

        [BindRequired]
        [Required(ErrorMessage = "Appointment date is required.")]
        public DateOnly Date { get; set; }

        [BindRequired]
        [Required(ErrorMessage = "Appointment time is required.")]
        public TimeOnly Time { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Appointment number must be positive.")]
        public int Number { get; set; }
    }

    // Additional fields used only for authorized Admin operations.
    public class AdminAppointmentInputVM : AppointmentInputVM
    {
        [Range(1, int.MaxValue, ErrorMessage = "Select a valid patient.")]
        public int PatientId { get; set; }

        [Required(ErrorMessage = "Status is required.")]
        [RegularExpression(@"^(Pending|Confirmed|Cancelled)$",
            ErrorMessage = "Select a valid appointment status.")]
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
        [Range(1, int.MaxValue)]
        public int Id { get; set; }
    }
}
