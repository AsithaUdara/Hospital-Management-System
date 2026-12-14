using Dataaccess.Repository.UnitofWork;
using HospitalManagementSystemweb.Models;
using HospitalManagementSystemweb.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Models.Models.ViewModel.Input;
using Controller = Microsoft.AspNetCore.Mvc.Controller;
using HttpGetAttribute = Microsoft.AspNetCore.Mvc.HttpGetAttribute;
using HttpPostAttribute = Microsoft.AspNetCore.Mvc.HttpPostAttribute;
using SelectListItem = Microsoft.AspNetCore.Mvc.Rendering.SelectListItem;

namespace HospitalManagementSystemweb.Areas.Admin.Controllers
{
    // SC-B01 / SC-B05: restrict doctor management to Admin area and Admin role (TH-B01, TH-B07, R-AUTHZ-04).
    [Area("Admin")]
    [Authorize(Roles = AppRoles.Admin)]
    public class DoctorsController : Controller
    {
        private readonly IUnitofwork unitofwork;
        private readonly IWebHostEnvironment _enviroment;

        public DoctorsController(IUnitofwork context, IWebHostEnvironment environment)
        {
            unitofwork = context;
            _enviroment = environment;
        }

        //Index
        public IActionResult Index()
        {
            var doctors = unitofwork.DoctorR.GetAll(includeProperties: "Department");
            return View(doctors);
        }

        //Create
        public IActionResult Create()
        {
            IEnumerable<SelectListItem> departments = unitofwork.DepartmentR.GetAll().Select(d => new SelectListItem
            {
                Text = d.Name,
                Value = d.Id.ToString()
            });

            ViewBag.departments = departments;

            return View(new DoctorInputVM());
        }

        // SC-INP-E01: Bind only to a dedicated input ViewModel.
        [HttpPost]
        public IActionResult Create(DoctorInputVM vm)
        {
            if (ModelState.IsValid)
            {
                var doctor = new Doctor
                {
                    Name = vm.Name,
                    Specialization = vm.Specialization,
                    Phone = vm.Phone,
                    Email = vm.Email,
                    AppointmentFee = vm.AppointmentFee,
                    YearsofExperience = vm.YearsofExperience,
                    DepartmentId = vm.DepartmentId
                };

                unitofwork.DoctorR.Add(doctor);
                unitofwork.Save();

                TempData["success"] = " Added Successfully";
                return RedirectToAction("Index");
            }
            else
            {
                IEnumerable<SelectListItem> departments = unitofwork.DepartmentR.GetAll().Select(d => new SelectListItem
                {
                    Text = d.Name,
                    Value = d.Id.ToString()
                });

                ViewBag.departments = departments;

                return View(vm);
            }
        }

        //Edit
        public IActionResult Edit(int id)
        {
            var doctor = unitofwork.DoctorR.Get(d => d.Id == id);

            IEnumerable<SelectListItem> departments = unitofwork.DepartmentR.GetAll().Select(d => new SelectListItem
            {
                Text = d.Name,
                Value = d.Id.ToString()
            });

            ViewBag.departments = departments;

            if (doctor != null)
            {
                var vm = new DoctorInputVM
                {
                    Id = doctor.Id,
                    Name = doctor.Name,
                    Specialization = doctor.Specialization,
                    Phone = doctor.Phone,
                    Email = doctor.Email,
                    AppointmentFee = doctor.AppointmentFee,
                    YearsofExperience = doctor.YearsofExperience,
                    DepartmentId = doctor.DepartmentId
                };

                return View(vm);
            }

            return NotFound();
        }

        // SC-INP-E01: Load the existing entity and map only permitted fields.
        [HttpPost]
        public IActionResult Edit(DoctorInputVM vm)
        {
            if (ModelState.IsValid)
            {
                var doctor = unitofwork.DoctorR.Get(d => d.Id == vm.Id);

                if (doctor == null)
                {
                    return NotFound();
                }

                doctor.Name = vm.Name;
                doctor.Specialization = vm.Specialization;
                doctor.Phone = vm.Phone;
                doctor.Email = vm.Email;
                doctor.AppointmentFee = vm.AppointmentFee;
                doctor.YearsofExperience = vm.YearsofExperience;
                doctor.DepartmentId = vm.DepartmentId;

                unitofwork.Save();

                TempData["update"] = " Updated Successfullly ";
                return RedirectToAction("Index");
            }
            else
            {
                IEnumerable<SelectListItem> departments = unitofwork.DepartmentR.GetAll().Select(d => new SelectListItem
                {
                    Text = d.Name,
                    Value = d.Id.ToString()
                });

                ViewBag.departments = departments;

                return View(vm);
            }
        }

        //Delete
        public IActionResult Delete(int id)
        {
            var doctor = unitofwork.DoctorR.Get(d => d.Id == id);

            IEnumerable<SelectListItem> departments = unitofwork.DepartmentR.GetAll().Select(d => new SelectListItem
            {
                Text = d.Name,
                Value = d.Id.ToString()
            });

            ViewBag.departments = departments;

            if (doctor != null)
            {
                return View(doctor);
            }

            return NotFound();
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var doctor = unitofwork.DoctorR.Get(d => d.Id == id);

            if (doctor == null)
            {
                return NotFound();
            }

            unitofwork.DoctorR.remove(doctor);
            unitofwork.Save();

            TempData["delete"] = " Deleted Successfully ";
            return RedirectToAction("Index");
        }

        #region APICALLS

        [HttpGet]
        public IActionResult GetAll()
        {
            IEnumerable<Doctor> doctors = unitofwork.DoctorR.GetAll(includeProperties: "Department");
            return Json(new { data = doctors });
        }

        #endregion
    }
}