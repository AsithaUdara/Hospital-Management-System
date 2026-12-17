using Dataaccess.Repository.UnitofWork;
using HospitalManagementSystemweb.Models;
using HospitalManagementSystemweb.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

// MEMBER F - SC-F01: Required for endpoint-level rate limiting.
using Microsoft.AspNetCore.RateLimiting;

using Models.Models.ViewModel.Input;

namespace HospitalManagementSystemweb.Areas.Admin.Controllers
{
    // SC-B01 / SC-B05: restrict patient administration to Admin area and Admin/Receptionist roles (TH-B02, TH-B02b, TH-B07).
    [Area("Admin")]
    [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.Receptionist}")]
    public class PatientController : Controller
    {
        private readonly IUnitofwork unitofwork;

        public PatientController(IUnitofwork _unitofwork)
        {
            unitofwork = _unitofwork;
        }

        //Index
        public IActionResult Index()
        {
            IEnumerable<Patient> patients = unitofwork.PatientR.GetAll();
            return View(patients);
        }

        public IActionResult Create()
        {
            return View(new PatientInputVM());
        }

        // SC-INP-E01: Bind only to a dedicated input ViewModel.
        [HttpPost]
        public IActionResult Create(PatientInputVM vm)
        {
            if (ModelState.IsValid)
            {
                var patient = new Patient
                {
                    Name = vm.Name,
                    Age = vm.Age,
                    Gender = vm.Gender,
                    Phone = vm.Phone,
                    Address = vm.Address,
                    BloodGroup = vm.BloodGroup,
                    EmergencyContact = vm.EmergencyContact
                };

                unitofwork.PatientR.Add(patient);
                unitofwork.Save();

                TempData["success"] = " Added Successfully";
                return RedirectToAction("Index");
            }

            return View(vm);
        }

        //Edit
        public IActionResult Edit(int id)
        {
            var patient = unitofwork.PatientR.Get(p => p.Id == id);

            if (patient != null)
            {
                var vm = new PatientInputVM
                {
                    Id = patient.Id,
                    Name = patient.Name,
                    Age = patient.Age,
                    Gender = patient.Gender,
                    Phone = patient.Phone,
                    Address = patient.Address,
                    BloodGroup = patient.BloodGroup,
                    EmergencyContact = patient.EmergencyContact
                };

                return View(vm);
            }

            return NotFound();
        }

        // SC-INP-E01: Load the existing entity and map only permitted fields.
        [HttpPost]
        public IActionResult Edit(PatientInputVM vm)
        {
            // SC-INP-E03: Reject invalid patient identifiers.
            if (vm.Id <= 0)
            {
                return BadRequest();
            }

            if (ModelState.IsValid)
            {
                var patient = unitofwork.PatientR.Get(p => p.Id == vm.Id);

                if (patient == null)
                {
                    return NotFound();
                }

                patient.Name = vm.Name;
                patient.Age = vm.Age;
                patient.Gender = vm.Gender;
                patient.Phone = vm.Phone;
                patient.Address = vm.Address;
                patient.BloodGroup = vm.BloodGroup;
                patient.EmergencyContact = vm.EmergencyContact;

                unitofwork.Save();

                TempData["update"] = " Updated Successfullly ";
                return RedirectToAction("Index");
            }

            return View(vm);
        }

        //Delete
        public IActionResult Delete(int id)
        {
            var patient = unitofwork.PatientR.Get(p => p.Id == id);

            if (patient != null)
            {
                return View(patient);
            }

            return NotFound();
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            // SC-INP-E03: Reject invalid delete requests.
            if (!ModelState.IsValid || id <= 0)
            {
                return BadRequest();
            }

            var patient = unitofwork.PatientR.Get(p => p.Id == id);

            if (patient == null)
            {
                return NotFound();
            }

            unitofwork.PatientR.remove(patient);
            unitofwork.Save();

            TempData["delete"] = " Deleted Successfully";
            return RedirectToAction("Index");
        }

        #region APICALLS

        [HttpGet]

        // MEMBER F - SC-F01:
        // Apply the PatientGetAll rate-limiting policy to this endpoint.
        // The policy is configured in Program.cs:
        // 30 requests per minute per client IP using a sliding window.
        [EnableRateLimiting("PatientGetAll")]
        public IActionResult GetAll()
        {
            // SC-B02: project explicitly to the Admin DataTable fields instead of serializing raw EF entities (R-AUTHZ-05, TH-B02).
            var patients = unitofwork.PatientR.GetAll().Select(p => new
            {
                id = p.Id,
                name = p.Name,
                age = p.Age,
                bloodGroup = p.BloodGroup,
                gender = p.Gender,
                phone = p.Phone,
                emergencyContact = p.EmergencyContact,
                address = p.Address
            });

            return Json(new { data = patients });
        }

        #endregion
    }
}