using System;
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
    public class VaccinationController : Controller
    {
        private readonly IVaccinationAppService _vaccinationAppService;
        private readonly IPatientAppService _patientAppService;

        public VaccinationController(
            IVaccinationAppService vaccinationAppService,
            IPatientAppService patientAppService)
        {
            _vaccinationAppService = vaccinationAppService;
            _patientAppService = patientAppService;
        }

        [HttpGet]
        public async Task<IActionResult> Select()
        {
            var vaccinations = (await _vaccinationAppService.SelectAll()).ToList();
            return View(vaccinations);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await SetPatientsSelectList();
            var model = new Vaccination
            {
                DateGiven = DateTime.Today
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Vaccination vaccination)
        {
            if (ModelState.IsValid)
            {
                await _vaccinationAppService.Create(vaccination);
                return RedirectToAction(nameof(Select));
            }

            await SetPatientsSelectList(vaccination.PatientId);
            return View(vaccination);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var vaccination = await _vaccinationAppService.SelectById(id);
            if (vaccination == null)
            {
                return NotFound();
            }

            await SetPatientsSelectList(vaccination.PatientId);
            return View(vaccination);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Vaccination vaccination)
        {
            if (ModelState.IsValid)
            {
                bool edited = await _vaccinationAppService.Edit(vaccination);
                if (!edited)
                {
                    return NotFound();
                }
                return RedirectToAction(nameof(Select));
            }

            await SetPatientsSelectList(vaccination.PatientId);
            return View(vaccination);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            await _vaccinationAppService.Delete(id);
            return RedirectToAction(nameof(Select));
        }

        private async Task SetPatientsSelectList(int? selectedPatientId = null)
        {
            var patients = (await _patientAppService.SelectAll())
                .Select(p => new
                {
                    p.Id,
                    FullName = $"{p.LastName} {p.FirstName} ({p.InsuranceNumber})"
                });

            ViewBag.Patients = new SelectList(patients, "Id", "FullName", selectedPatientId);
        }
    }
}