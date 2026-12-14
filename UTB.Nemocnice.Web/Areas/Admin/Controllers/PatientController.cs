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
    [Authorize(Roles = $"{nameof(Roles.Admin)}, {nameof(Roles.Doctor)}, {nameof(Roles.Nurse)}")]
    public class PatientController : Controller
    {
        private readonly IPatientAppService _patientAppService;
        private readonly IUserAppService _userAppService;

        public PatientController(IPatientAppService patientAppService, IUserAppService userAppService)
        {
            _patientAppService = patientAppService;
            _userAppService = userAppService;
        }

        [HttpGet]
        public async Task<IActionResult> Select()
        {
            var patients = (await _patientAppService.SelectAll()).ToList();
            var users = await _userAppService.SelectAll();
            ViewBag.UserLogins = users.ToDictionary(u => u.Id, u => u.UserName);
            return View(patients);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await PopulateUsersSelectList();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Domain.Entities.Patient patient)
        {
            await ValidateUniqueUserLink(patient);

            if (ModelState.IsValid)
            {
                await _patientAppService.Create(patient);
                return RedirectToAction(nameof(Select));
            }

            await PopulateUsersSelectList(patient.UserId);
            return View(patient);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var patient = await _patientAppService.SelectById(id);
            if (patient == null)
            {
                return NotFound();
            }

            await PopulateUsersSelectList(patient.UserId, patient.Id);
            return View(patient);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Domain.Entities.Patient patient)
        {
            await ValidateUniqueUserLink(patient);

            if (ModelState.IsValid)
            {
                bool edited = await _patientAppService.Edit(patient);
                if (!edited)
                {
                    return NotFound();
                }
                return RedirectToAction(nameof(Select));
            }

            await PopulateUsersSelectList(patient.UserId, patient.Id);
            return View(patient);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            await _patientAppService.Delete(id);
            return RedirectToAction(nameof(Select));
        }

        private async Task ValidateUniqueUserLink(Domain.Entities.Patient patient)
        {
            if (patient.UserId.HasValue)
            {
                var allPatients = await _patientAppService.SelectAll();
                if (allPatients.Any(p => p.UserId == patient.UserId && p.Id != patient.Id))
                {
                    ModelState.AddModelError(nameof(patient.UserId), "Tento uživatelský účet je již přiřazen k jinému pacientovi.");
                }
            }
        }

        private async Task PopulateUsersSelectList(int? selectedUserId = null, int? currentPatientId = null)
        {
            var allUsers = await _userAppService.SelectAll();
            var allPatients = await _patientAppService.SelectAll();
            var assignedUserIds = allPatients
                .Where(p => p.UserId.HasValue && p.Id != currentPatientId)
                .Select(p => p.UserId!.Value)
                .ToHashSet();

            var availablePatientUsers = allUsers
                .Where(u => u.Role == Roles.Patient && !assignedUserIds.Contains(u.Id))
                .Select(u => new
                {
                    u.Id,
                    Display = $"{u.UserName} ({u.FirstName} {u.LastName})"
                })
                .ToList();

            ViewBag.Users = new SelectList(availablePatientUsers, "Id", "Display", selectedUserId);
        }
    }
}