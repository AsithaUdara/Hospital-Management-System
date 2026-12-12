using Dataaccess.Repository.UnitofWork;
using HospitalManagementSystemweb.Security;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
//using Models.Models.ViewModel;
using Models.Models;
using Models.Models.ViewModel;

namespace HospitalManagementSystemweb.Areas.Admin.Controllers
{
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
            var doctors = unitofwork.DoctorR.GetAll().Select(d => new SelectListItem
            {
                Text = d.Name,
                Value = d.Id.ToString()
            });
            IEnumerable<SelectListItem> patients = unitofwork.PatientR.GetAll().Select(p => new SelectListItem
            {
                Text = p.Name,
                Value = p.Id.ToString()
            });
            AppointmentVM appointmentVM = new AppointmentVM
            {
                appointment = new(),
                doctorsSL = doctors,
                patientsSL = patients
            };
            return View(appointmentVM);
        }
        [HttpPost]
        public IActionResult Book(AppointmentVM vm)
        {

            if (ModelState.IsValid)
            {
                unitofwork.AppointmentR.Add(vm.appointment);
                unitofwork.Save();
                TempData["success"] = " Added Successfully";
                return RedirectToAction("Index");
            }
            else
            {
                var doctors = unitofwork.DoctorR.GetAll().Select(d => new SelectListItem
                {
                    Text = d.Name,
                    Value = d.Id.ToString()
                });
                IEnumerable<SelectListItem> patients = unitofwork.PatientR.GetAll().Select(p => new SelectListItem
                {
                    Text = p.Name,
                    Value = p.Id.ToString()
                });
                AppointmentVM appointmentVM = new AppointmentVM
                {
                    appointment = vm.appointment,
                    doctorsSL = doctors,
                    patientsSL = patients
                };
                return View(appointmentVM);
            }
        }

        //Edit
        public IActionResult Edit(int id)
        {
            var doctors = unitofwork.DoctorR.GetAll().Select(d => new SelectListItem
            {
                Text = d.Name,
                Value = d.Id.ToString()
            });
            IEnumerable<SelectListItem> patients = unitofwork.PatientR.GetAll().Select(p => new SelectListItem
            {
                Text = p.Name,
                Value = p.Id.ToString()
            });
            AppointmentVM appointment = new AppointmentVM
            {
                appointment = unitofwork.AppointmentR.Get(a => a.Id == id),
                doctorsSL = doctors,
                patientsSL = patients
            };

            if (appointment != null)
            {
                return View(appointment);
            }

            return NotFound();
        }
        [HttpPost]
        public IActionResult Edit(AppointmentVM app)
        {

            unitofwork.AppointmentR.Update(app.appointment);
            unitofwork.Save();
            TempData["update"] = " Updated Successfullly ";
            return RedirectToAction("Index");
        }

        //Delete
        public IActionResult Delete(int id)
        {
            var doctors = unitofwork.DoctorR.GetAll().Select(d => new SelectListItem
            {
                Text = d.Name,
                Value = d.Id.ToString()
            });
            IEnumerable<SelectListItem> patients = unitofwork.PatientR.GetAll().Select(p => new SelectListItem
            {
                Text = p.Name,
                Value = p.Id.ToString()
            });
            AppointmentVM appointment = new AppointmentVM
            {
                appointment = unitofwork.AppointmentR.Get(a => a.Id == id),
                doctorsSL = doctors,
                patientsSL = patients
            };

            if (appointment != null)
            {
                return View(appointment);
            }

            return NotFound();
        }
        [HttpPost]
        public IActionResult Delete(AppointmentVM app)
        {
            if (app != null)
            {
                unitofwork.AppointmentR.remove(app.appointment);
                unitofwork.Save();
                TempData["delete"] = " Deleted Successfully";
                return RedirectToAction("Index");
            }
            return NotFound();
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


