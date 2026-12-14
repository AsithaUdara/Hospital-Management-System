
//using Models.Models.ViewModel;
using Dataaccess.Repository.UnitofWork;
using HospitalManagementSystemweb.Dataaccess.Data;
using HospitalManagementSystemweb.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Models.Models;
using Models.Models.ViewModel.Input;

namespace HospitalManagementSystemweb.Areas.Admin.Controllers
{
    // SC-B01 / SC-B05: restrict department management to Admin area and Admin role (TH-B01, TH-B07, R-AUTHZ-04).
    [Area("Admin")]
    [Authorize(Roles = AppRoles.Admin)]
    public class DepartmentController : Controller
    {
        private readonly MyCmsDbContext _db;
        private readonly IUnitofwork unitofwork;

        public DepartmentController(IUnitofwork _unitofwork, MyCmsDbContext db)
        {
            unitofwork = _unitofwork;
            _db = db;
        }

        //Index
        public IActionResult Index()
        {
            var deparment = unitofwork.DepartmentR.GetAll();
            return View(deparment);
        }

        [HttpPost]
        public IActionResult Index(string? search)
        {
            return View();
        }

        //Create
        public IActionResult Create()
        {
            return View(new DepartmentInputVM());
        }

        // SC-INP-E01: Bind only to a dedicated input ViewModel.
        [HttpPost]
        public IActionResult Create(DepartmentInputVM vm)
        {
            if (ModelState.IsValid)
            {
                var dep = new Department
                {
                    Name = vm.Name
                };

                unitofwork.DepartmentR.Add(dep);
                unitofwork.Save();

                TempData["success"] = " Added Successfully";
                return RedirectToAction("Index");
            }

            return View(vm);
        }

        //Edit
        public IActionResult Edit(int id)
        {
            var department = unitofwork.DepartmentR.Get(p => p.Id == id);

            if (department != null)
            {
                var vm = new DepartmentInputVM
                {
                    Id = department.Id,
                    Name = department.Name
                };

                return View(vm);
            }

            return NotFound();
        }

        // SC-INP-E01: Load the existing entity and map only permitted fields.
        [HttpPost, ActionName("Edit")]
        public IActionResult EditConfirm(DepartmentInputVM vm)
        {
            // SC-INP-E03: Reject invalid department identifiers.
            if (vm.Id <= 0)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return View("Edit", vm);
            }

            var department = unitofwork.DepartmentR.Get(p => p.Id == vm.Id);

            if (department == null)
            {
                return NotFound();
            }

            department.Name = vm.Name;

            unitofwork.Save();

            TempData["update"] = " Updated Successfullly ";
            return RedirectToAction("Index");
        }

        //Delete
        public IActionResult Delete(int id)
        {
            var department = unitofwork.DepartmentR.Get(p => p.Id == id);

            if (department != null)
            {
                return View(department);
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

            var department = unitofwork.DepartmentR.Get(d => d.Id == id);

            if (department != null)
            {
                unitofwork.DepartmentR.remove(department);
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
            IEnumerable<Department> departments = unitofwork.DepartmentR.GetAll();
            return Json(new { data = departments });
        }

        #endregion
    }
}
