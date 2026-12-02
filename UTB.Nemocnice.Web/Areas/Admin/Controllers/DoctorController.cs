using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using UTB.Nemocnice.Application.Abstraction;
using UTB.Nemocnice.Domain.Entities;
using UTB.Nemocnice.Domain.Entities.Enums;

namespace UTB.Nemocnice.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = nameof(Roles.Admin))]
    public class DoctorController : Controller
    {
        private readonly IDoctorAppService _doctorAppService;
        private readonly IDepartmentAppService _departmentAppService;

        public DoctorController(IDoctorAppService doctorAppService, IDepartmentAppService departmentAppService)
        {
            _doctorAppService = doctorAppService;
            _departmentAppService = departmentAppService;
        }

        [HttpGet]
        public async Task<IActionResult> Select()
        {
            var doctors = (await _doctorAppService.SelectAll()).ToList();
            return View(doctors);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await SetDepartmentsSelectList();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Doctor doctor)
        {
            if (ModelState.IsValid)
            {
                await _doctorAppService.Create(doctor);
                return RedirectToAction(nameof(Select));
            }

            await SetDepartmentsSelectList(doctor.DepartmentId);
            return View(doctor);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var doctor = await _doctorAppService.SelectById(id);
            if (doctor == null)
            {
                return NotFound();
            }

            await SetDepartmentsSelectList(doctor.DepartmentId);
            return View(doctor);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Doctor doctor)
        {
            if (ModelState.IsValid)
            {
                bool edited = await _doctorAppService.Edit(doctor);
                if (!edited)
                {
                    return NotFound();
                }
                return RedirectToAction(nameof(Select));
            }

            await SetDepartmentsSelectList(doctor.DepartmentId);
            return View(doctor);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            await _doctorAppService.Delete(id);
            return RedirectToAction(nameof(Select));
        }

        private async Task SetDepartmentsSelectList(int? selectedDepartmentId = null)
        {
            var departments = await _departmentAppService.SelectAll();
            ViewBag.Departments = new SelectList(departments, nameof(Department.Id), nameof(Department.Name), selectedDepartmentId);
        }
    }
}