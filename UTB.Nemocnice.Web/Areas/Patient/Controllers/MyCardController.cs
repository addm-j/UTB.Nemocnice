using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UTB.Nemocnice.Application.Abstraction;
using UTB.Nemocnice.Application.ViewModels;
using UTB.Nemocnice.Domain.Entities.Enums;

namespace UTB.Nemocnice.Web.Areas.Patient.Controllers
{
    [Area("Patient")]
    [Authorize(Roles = nameof(Roles.Patient))]
    public class MyCardController : Controller
    {
        private readonly IPatientAppService _patientAppService;
        private readonly IMedicalRecordAppService _medicalRecordAppService;
        private readonly IVaccinationAppService _vaccinationAppService;

        public MyCardController(
            IPatientAppService patientAppService,
            IMedicalRecordAppService medicalRecordAppService,
            IVaccinationAppService vaccinationAppService)
        {
            _patientAppService = patientAppService;
            _medicalRecordAppService = medicalRecordAppService;
            _vaccinationAppService = vaccinationAppService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            string? idValue = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(idValue, out int userId))
            {
                return Challenge();
            }

            var patient = await _patientAppService.SelectByUserId(userId);
            if (patient == null)
            {
                ViewBag.MissingPatientCard = true;
                return View(new PatientCardViewModel());
            }

            var records = await _medicalRecordAppService.SelectByPatientId(patient.Id);
            var vaccinations = await _vaccinationAppService.SelectByPatientId(patient.Id);

            var model = new PatientCardViewModel
            {
                Patient = patient,
                MedicalRecords = records.ToList(),
                Vaccinations = vaccinations.ToList()
            };

            return View(model);
        }
    }
}