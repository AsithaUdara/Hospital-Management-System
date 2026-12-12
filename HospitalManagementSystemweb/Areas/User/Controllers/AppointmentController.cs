using Dataaccess.Repository.UnitofWork;
using HospitalManagementSystemweb.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
//using Models.Models.ViewModel;
using Models.Models;
using Models.Models.ViewModel;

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

            return View(BuildAppointmentVM(new Appointment()));
        }

        [HttpPost]
        public IActionResult Book(AppointmentVM vm)
        {
            var input = vm?.appointment ?? new Appointment();
            var isAdmin = User.IsInRole(AppRoles.Admin);
            int? boundPatientId = null;

            if (!isAdmin)
            {
                boundPatientId = User.GetPatientId();
                if (boundPatientId == null)
                {
                    return Forbid();
                }

                // SC-B04: patients cannot supply PatientId or Status; server assigns both (TH-B06, R-AUTHZ-07).
                ModelState.Remove("appointment.PatientId");
                ModelState.Remove("appointment.Status");
            }

            if (ModelState.IsValid)
            {
                var appointmentToCreate = new Appointment
                {
                    Date = input.Date,
                    Time = input.Time,
                    Number = input.Number,
                    DoctorId = input.DoctorId,
                    PatientId = isAdmin ? input.PatientId : boundPatientId!.Value,
                    Status = isAdmin ? input.Status : "Pending"
                };

                unitofwork.AppointmentR.Add(appointmentToCreate);
                unitofwork.Save();
                TempData["success"] = " Added Successfully";
                return RedirectToAction("Index");
            }

            return View(BuildAppointmentVM(input));
        }

        //Edit
        public IActionResult Edit(int id)
        {
            var denial = TryFindOwnedAppointment(id, out var existing);
            if (denial != null)
            {
                return denial;
            }

            return View(BuildAppointmentVM(existing!));
        }

        [HttpPost]
        public IActionResult Edit(AppointmentVM app)
        {
            if (app?.appointment == null)
            {
                return NotFound();
            }

            // SC-B03: verify ownership before validating or modifying the appointment (TH-B04, TH-B05, R-AUTHZ-02).
            var denial = TryFindOwnedAppointment(app.appointment.Id, out var existing);
            if (denial != null)
            {
                return denial;
            }

            if (!User.IsInRole(AppRoles.Admin))
            {
                ModelState.Remove("appointment.Status");
                ModelState.Remove("appointment.PatientId");
            }

            if (!ModelState.IsValid)
            {
                return View(BuildAppointmentVM(app.appointment));
            }

            existing!.Date = app.appointment.Date;
            existing.Time = app.appointment.Time;
            existing.Number = app.appointment.Number;
            existing.DoctorId = app.appointment.DoctorId;
            if (User.IsInRole(AppRoles.Admin))
            {
                existing.PatientId = app.appointment.PatientId;
                existing.Status = app.appointment.Status;
            }

            unitofwork.AppointmentR.Update(existing);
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

        [HttpPost]
        public IActionResult Delete(AppointmentVM app)
        {
            if (app?.appointment == null)
            {
                return NotFound();
            }

            // SC-B03: re-fetch from DB and verify ownership before deletion (TH-B05, R-AUTHZ-06).
            var denial = TryFindOwnedAppointment(app.appointment.Id, out var existing);
            if (denial != null)
            {
                return denial;
            }

            unitofwork.AppointmentR.remove(existing!);
            unitofwork.Save();
            TempData["delete"] = " Deleted Successfully";
            return RedirectToAction("Index");
        }

        // SC-B03: centralized object-level ownership check for appointments (IDOR prevention).
        private IActionResult? TryFindOwnedAppointment(int id, out Appointment? appointment)
        {
            appointment = unitofwork.AppointmentR.Get(a => a.Id == id);
            if (appointment == null)
            {
                return NotFound();
            }

            if (!User.IsInRole(AppRoles.Admin))
            {
                var patientId = User.GetPatientId();
                if (patientId == null || appointment.PatientId != patientId.Value)
                {
                    return Forbid();
                }
            }

            return null;
        }

        private AppointmentVM BuildAppointmentVM(Appointment appointment)
        {
            var doctors = unitofwork.DoctorR.GetAll().Select(d => new SelectListItem
            {
                Text = d.Name,
                Value = d.Id.ToString()
            });
            var patients = User.IsInRole(AppRoles.Admin)
                ? unitofwork.PatientR.GetAll().Select(p => new SelectListItem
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

            // SC-B02: project to minimal fields so Patient PII (Phone, Address, BloodGroup, EmergencyContact) is never exposed (TH-B03, R-AUTHZ-08).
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

        // SC-B02: restrict hospital-wide appointment listings to Admin; scope patients to their own PatientId.
        private bool TryGetScopedAppointments(out IEnumerable<Appointment> appointments)
        {
            var all = unitofwork.AppointmentR.GetAll(includeProperties: "Doctor,Patient");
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

            appointments = all.Where(a => a.PatientId == patientId.Value).ToList();
            return true;
        }

        #endregion



    }
}


