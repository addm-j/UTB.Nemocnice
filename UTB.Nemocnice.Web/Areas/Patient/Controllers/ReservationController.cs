using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using UTB.Nemocnice.Application.Abstraction;
using UTB.Nemocnice.Application.ViewModels;
using UTB.Nemocnice.Domain.Entities;
using UTB.Nemocnice.Domain.Entities.Enums;

namespace UTB.Nemocnice.Web.Areas.Patient.Controllers
{
    [Area("Patient")]
    [Authorize(Roles = nameof(Roles.Patient))]
    public class ReservationController : Controller
    {
        private readonly IAppointmentAppService _appointmentAppService;
        private readonly IPatientAppService _patientAppService;
        private readonly IDepartmentAppService _departmentAppService;
        private readonly IDoctorAppService _doctorAppService;

        public ReservationController(
            IAppointmentAppService appointmentAppService,
            IPatientAppService patientAppService,
            IDepartmentAppService departmentAppService,
            IDoctorAppService doctorAppService)
        {
            _appointmentAppService = appointmentAppService;
            _patientAppService = patientAppService;
            _departmentAppService = departmentAppService;
            _doctorAppService = doctorAppService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int? selectedDepartmentId, int? selectedDoctorId, AppointmentType? selectedType)
        {
            var patient = await GetCurrentPatientAsync();
            if (patient == null)
            {
                ViewBag.MissingPatientCard = true;
                return View(new ReservationViewModel());
            }

            var available = await _appointmentAppService.SelectAvailable(selectedDepartmentId, selectedDoctorId, selectedType);
            var mine = await _appointmentAppService.SelectByPatientId(patient.Id);

            await PopulateFilterSelectLists(selectedDepartmentId, selectedDoctorId);

            var model = new ReservationViewModel
            {
                SelectedDepartmentId = selectedDepartmentId,
                SelectedDoctorId = selectedDoctorId,
                SelectedType = selectedType,
                AvailableAppointments = available.ToList(),
                MyAppointments = mine.ToList()
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reserve(int appointmentId)
        {
            var patient = await GetCurrentPatientAsync();
            if (patient == null)
            {
                TempData["ErrorMessage"] = "Váš účet není propojen s kartou pacienta.";
                return RedirectToAction(nameof(Index));
            }

            string? error = await _appointmentAppService.ReserveAsync(appointmentId, patient.Id);
            if (error == null)
            {
                TempData["SuccessMessage"] = "Termín byl úspěšně rezervován.";
            }
            else
            {
                TempData["ErrorMessage"] = error;
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int appointmentId)
        {
            var patient = await GetCurrentPatientAsync();
            if (patient == null)
            {
                TempData["ErrorMessage"] = "Váš účet není propojen s kartou pacienta.";
                return RedirectToAction(nameof(Index));
            }

            string? error = await _appointmentAppService.CancelReservationAsync(appointmentId, patient.Id);
            if (error == null)
            {
                TempData["SuccessMessage"] = "Rezervace byla zrušena a termín byl opět uvolněn.";
            }
            else
            {
                TempData["ErrorMessage"] = error;
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task<Domain.Entities.Patient?> GetCurrentPatientAsync()
        {
            string? idValue = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(idValue, out int userId))
            {
                return null;
            }

            return await _patientAppService.SelectByUserId(userId);
        }

        private async Task PopulateFilterSelectLists(int? selectedDepartmentId, int? selectedDoctorId)
        {
            var departments = await _departmentAppService.SelectAll();
            ViewBag.Departments = new SelectList(departments, nameof(Department.Id), nameof(Department.Name), selectedDepartmentId);

            var doctors = (await _doctorAppService.SelectAll())
                .Select(d => new
                {
                    d.Id,
                    FullName = $"MUDr. {d.FirstName} {d.LastName} ({d.Specialization})"
                });
            ViewBag.Doctors = new SelectList(doctors, "Id", "FullName", selectedDoctorId);
        }
    }
}