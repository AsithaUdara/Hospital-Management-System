using Dataaccess.Repository.UnitofWork;
using HospitalManagementSystemweb.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

// MEMBER F - SC-F05: Required for endpoint-level rate limiting.
using Microsoft.AspNetCore.RateLimiting;

using Models.Models;
using Models.Models.ViewModel;
using Models.Models.ViewModel.Input;

namespace HospitalManagementSystemweb.Areas.User.Controllers
{
    // SC-B05: isolate AppointmentController to User area and require Patient or Admin role (TH-B07).
    [Area("User")]
    [Authorize(Roles = $"{AppRoles.Patient},{AppRoles.Admin}")]
    public class AppointmentController : Controller
    {
        private readonly IUnitofwork unitofwork;

        public AppointmentController(IUnitofwork iuow)
        {
            unitofwork = iuow;
        }

        //Index
        public IActionResult Index()
        {
            if (!TryGetScopedAppointments(out var appointments))
            {
                return Forbid();
            }

            return View(appointments);
        }

        [HttpPost]
        public IActionResult Index(string? search)
        {
            return View();
        }

        //Create
        public IActionResult Book()
        {
            if (!User.IsInRole(AppRoles.Admin) && User.GetPatientId() == null)
            {
                return Forbid();
            }

            return View(BuildAppointmentFormVM(
                new AdminAppointmentInputVM()));
        }

        // SC-INP-E01: Bind to a dedicated input ViewModel.
        [HttpPost]

        // MEMBER F - SC-F05:
        // Apply the AppointmentBooking rate-limiting policy to booking submissions.
        // The policy is configured in Program.cs:
        // 5 requests per minute per client IP using a token bucket.
        [EnableRateLimiting("AppointmentBooking")]
        public IActionResult Book(AppointmentFormVM vm)
        {
            var input = vm.appointment;
            var isAdmin = User.IsInRole(AppRoles.Admin);
            int? boundPatientId = null;

            if (!isAdmin)
            {
                boundPatientId = User.GetPatientId();

                if (boundPatientId == null)
                {
                    return Forbid();
                }

                // SC-B04: patients cannot supply PatientId or Status;
                // server assigns both (TH-B06, R-AUTHZ-07).
                ModelState.Remove("appointment.PatientId");
                ModelState.Remove("appointment.Status");

                input.PatientId = boundPatientId.Value;
                input.Status = "Pending";
            }

            // SC-INP-E03: Verify appointment input and related records.
            ValidateAppointmentInput(input);

            if (ModelState.IsValid)
            {
                var appointmentToCreate = new Appointment
                {
                    Date = input.Date,
                    Time = input.Time,
                    Number = input.Number,
                    DoctorId = input.DoctorId,
                    PatientId = isAdmin
                        ? input.PatientId
                        : boundPatientId!.Value,
                    Status = isAdmin
                        ? input.Status
                        : "Pending"
                };

                unitofwork.AppointmentR.Add(appointmentToCreate);
                unitofwork.Save();

                TempData["success"] = " Added Successfully";
                return RedirectToAction("Index");
            }

            return View(BuildAppointmentFormVM(input));
        }

        //Edit
        public IActionResult Edit(int id)
        {
            var denial = TryFindOwnedAppointment(id, out var existing);

            if (denial != null)
            {
                return denial;
            }

            var input = new AdminAppointmentInputVM
            {
                Id = existing!.Id,
                Date = existing.Date,
                Time = existing.Time,
                Number = existing.Number,
                DoctorId = existing.DoctorId,
                PatientId = existing.PatientId,
                Status = existing.Status
            };

            return View(BuildAppointmentFormVM(input));
        }

        // SC-INP-E01: Map only permitted fields to the existing entity.
        [HttpPost]
        public IActionResult Edit(AppointmentFormVM app)
        {
            var input = app.appointment;

            // SC-INP-E03: Reject invalid appointment identifiers.
            if (input.Id <= 0)
            {
                return BadRequest();
            }

            // SC-B03: verify ownership before validating or modifying
            // the appointment (TH-B04, TH-B05, R-AUTHZ-02).
            var denial = TryFindOwnedAppointment(
                input.Id, out var existing);

            if (denial != null)
            {
                return denial;
            }

            var isAdmin = User.IsInRole(AppRoles.Admin);

            if (!isAdmin)
            {
                ModelState.Remove("appointment.Status");
                ModelState.Remove("appointment.PatientId");

                input.PatientId = existing!.PatientId;
                input.Status = existing.Status;
            }

            // SC-INP-E03: Verify appointment input and related records.
            ValidateAppointmentInput(input);

            if (!ModelState.IsValid)
            {
                return View(BuildAppointmentFormVM(input));
            }

            existing!.Date = input.Date;
            existing.Time = input.Time;
            existing.Number = input.Number;
            existing.DoctorId = input.DoctorId;

            if (isAdmin)
            {
                existing.PatientId = input.PatientId;
                existing.Status = input.Status;
            }

            // SC-INP-E01: Save the tracked entity without a blanket Update.
            unitofwork.Save();

            TempData["update"] = " Updated Successfullly ";
            return RedirectToAction("Index");
        }

        //Delete
        public IActionResult Delete(int id)
        {
            var denial = TryFindOwnedAppointment(id, out var existing);

            if (denial != null)
            {
                return denial;
            }

            return View(BuildAppointmentVM(existing!));
        }

        // SC-INP-E01: Bind only the identifier required for deletion.
        [HttpPost]
        public IActionResult Delete(
            [Bind(Prefix = "appointment")] AppointmentDeleteInputVM input)
        {
            // SC-INP-E03: Reject invalid delete requests.
            if (!ModelState.IsValid || input.Id <= 0)
            {
                return BadRequest();
            }

            // SC-B03: re-fetch from DB and verify ownership before
            // deletion (TH-B05, R-AUTHZ-06).
            var denial = TryFindOwnedAppointment(
                input.Id, out var existing);

            if (denial != null)
            {
                return denial;
            }

            unitofwork.AppointmentR.remove(existing!);
            unitofwork.Save();

            TempData["delete"] = " Deleted Successfully";
            return RedirectToAction("Index");
        }

        // SC-INP-E03: Validate appointment data and foreign keys.
        private void ValidateAppointmentInput(
            AdminAppointmentInputVM input)
        {
            if (input.DoctorId <= 0 ||
                unitofwork.DoctorR.Get(
                    d => d.Id == input.DoctorId) == null)
            {
                ModelState.AddModelError(
                    "appointment.DoctorId",
                    "The selected doctor does not exist.");
            }

            if (input.PatientId <= 0 ||
                unitofwork.PatientR.Get(
                    p => p.Id == input.PatientId) == null)
            {
                ModelState.AddModelError(
                    "appointment.PatientId",
                    "The selected patient does not exist.");
            }

            if (input.Date == default(DateOnly))
            {
                ModelState.AddModelError(
                    "appointment.Date",
                    "Enter a valid appointment date.");
            }
        }

        // SC-B03: centralized object-level ownership check
        // for appointments (IDOR prevention).
        private IActionResult? TryFindOwnedAppointment(
            int id, out Appointment? appointment)
        {
            appointment = unitofwork.AppointmentR.Get(a => a.Id == id);

            if (appointment == null)
            {
                return NotFound();
            }

            if (!User.IsInRole(AppRoles.Admin))
            {
                var patientId = User.GetPatientId();

                if (patientId == null ||
                    appointment.PatientId != patientId.Value)
                {
                    return Forbid();
                }
            }

            return null;
        }

        // SC-INP-E01: Build the dedicated form model and
        // populate dropdowns on the server.
        private AppointmentFormVM BuildAppointmentFormVM(
            AdminAppointmentInputVM input)
        {
            var doctors = unitofwork.DoctorR.GetAll()
                .Select(d => new SelectListItem
                {
                    Text = d.Name,
                    Value = d.Id.ToString()
                });

            var patients = User.IsInRole(AppRoles.Admin)
                ? unitofwork.PatientR.GetAll()
                    .Select(p => new SelectListItem
                    {
                        Text = p.Name,
                        Value = p.Id.ToString()
                    })
                : Enumerable.Empty<SelectListItem>();

            return new AppointmentFormVM
            {
                appointment = input,
                doctorsSL = doctors,
                patientsSL = patients
            };
        }

        // Existing display model retained for the Delete GET view.
        private AppointmentVM BuildAppointmentVM(Appointment appointment)
        {
            var doctors = unitofwork.DoctorR.GetAll()
                .Select(d => new SelectListItem
                {
                    Text = d.Name,
                    Value = d.Id.ToString()
                });

            var patients = User.IsInRole(AppRoles.Admin)
                ? unitofwork.PatientR.GetAll()
                    .Select(p => new SelectListItem
                    {
                        Text = p.Name,
                        Value = p.Id.ToString()
                    })
                : Enumerable.Empty<SelectListItem>();

            return new AppointmentVM
            {
                appointment = appointment,
                doctorsSL = doctors,
                patientsSL = patients
            };
        }

        #region APICALLS

        [HttpGet]
        public IActionResult GetAll()
        {
            if (!TryGetScopedAppointments(out var appointments))
            {
                return Forbid();
            }

            // SC-B02: project to minimal fields so Patient PII
            // (Phone, Address, BloodGroup, EmergencyContact) is
            // never exposed (TH-B03, R-AUTHZ-08).
            var projected = appointments.Select(a => new
            {
                id = a.Id,
                number = a.Number,
                status = a.Status,
                date = a.Date,
                time = a.Time,
                patient = new { name = a.Patient?.Name },
                doctor = new { name = a.Doctor?.Name }
            });

            return Json(new { data = projected });
        }

        // SC-B02: restrict hospital-wide appointment listings
        // to Admin; scope patients to their own PatientId.
        private bool TryGetScopedAppointments(
            out IEnumerable<Appointment> appointments)
        {
            var all = unitofwork.AppointmentR.GetAll(
                includeProperties: "Doctor,Patient");

            if (User.IsInRole(AppRoles.Admin))
            {
                appointments = all;
                return true;
            }

            var patientId = User.GetPatientId();

            if (patientId == null)
            {
                appointments = Enumerable.Empty<Appointment>();
                return false;
            }

            appointments = all
                .Where(a => a.PatientId == patientId.Value)
                .ToList();

            return true;
        }

        #endregion
    }
}