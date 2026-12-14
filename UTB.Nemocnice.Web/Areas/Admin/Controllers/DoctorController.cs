using System.Collections.Generic;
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
        private readonly IUserAppService _userAppService;

        public DoctorController(
            IDoctorAppService doctorAppService,
            IDepartmentAppService departmentAppService,
            IUserAppService userAppService)
        {
            _doctorAppService = doctorAppService;
            _departmentAppService = departmentAppService;
            _userAppService = userAppService;
        }

        [HttpGet]
        public async Task<IActionResult> Select()
        {
            var doctors = (await _doctorAppService.SelectAll()).ToList();
            var users = await _userAppService.SelectAll();
            ViewBag.UserLogins = users.ToDictionary(u => u.Id, u => u.UserName);
            return View(doctors);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await PopulateSelectLists();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Doctor doctor)
        {
            await ValidateUniqueUserLink(doctor);

            if (ModelState.IsValid)
            {
                await _doctorAppService.Create(doctor);
                return RedirectToAction(nameof(Select));
            }

            await PopulateSelectLists(doctor.DepartmentId, doctor.UserId);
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

            await PopulateSelectLists(doctor.DepartmentId, doctor.UserId, doctor.Id);
            return View(doctor);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Doctor doctor)
        {
            await ValidateUniqueUserLink(doctor);

            if (ModelState.IsValid)
            {
                bool edited = await _doctorAppService.Edit(doctor);
                if (!edited)
                {
                    return NotFound();
                }
                return RedirectToAction(nameof(Select));
            }

            await PopulateSelectLists(doctor.DepartmentId, doctor.UserId, doctor.Id);
            return View(doctor);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            await _doctorAppService.Delete(id);
            return RedirectToAction(nameof(Select));
        }

        private async Task ValidateUniqueUserLink(Doctor doctor)
        {
            if (doctor.UserId.HasValue)
            {
                var allDoctors = await _doctorAppService.SelectAll();
                if (allDoctors.Any(d => d.UserId == doctor.UserId && d.Id != doctor.Id))
                {
                    ModelState.AddModelError(nameof(doctor.UserId), "Tento uživatelský účet je již přiřazen k jinému lékaři.");
                }
            }
        }

        private async Task PopulateSelectLists(int? selectedDepartmentId = null, int? selectedUserId = null, int? currentDoctorId = null)
        {
            var departments = await _departmentAppService.SelectAll();
            ViewBag.Departments = new SelectList(departments, nameof(Department.Id), nameof(Department.Name), selectedDepartmentId);

            var allUsers = await _userAppService.SelectAll();
            var allDoctors = await _doctorAppService.SelectAll();
            var assignedUserIds = allDoctors
                .Where(d => d.UserId.HasValue && d.Id != currentDoctorId)
                .Select(d => d.UserId!.Value)
                .ToHashSet();

            var availableDoctorUsers = allUsers
                .Where(u => u.Role == Roles.Doctor && !assignedUserIds.Contains(u.Id))
                .Select(u => new
                {
                    u.Id,
                    Display = $"{u.UserName} ({u.FirstName} {u.LastName})"
                })
                .ToList();

            ViewBag.Users = new SelectList(availableDoctorUsers, "Id", "Display", selectedUserId);
        }
    }
}