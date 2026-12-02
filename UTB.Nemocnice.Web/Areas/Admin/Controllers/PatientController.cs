using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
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

        public PatientController(IPatientAppService patientAppService)
        {
            _patientAppService = patientAppService;
        }

        [HttpGet]
        public async Task<IActionResult> Select()
        {
            var patients = (await _patientAppService.SelectAll()).ToList();
            return View(patients);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Patient patient)
        {
            if (ModelState.IsValid)
            {
                await _patientAppService.Create(patient);
                return RedirectToAction(nameof(Select));
            }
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
            return View(patient);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Patient patient)
        {
            if (ModelState.IsValid)
            {
                bool edited = await _patientAppService.Edit(patient);
                if (!edited)
                {
                    return NotFound();
                }
                return RedirectToAction(nameof(Select));
            }
            return View(patient);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            await _patientAppService.Delete(id);
            return RedirectToAction(nameof(Select));
        }
    }
}