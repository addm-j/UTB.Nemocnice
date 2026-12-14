using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using UTB.Nemocnice.Application.Abstraction;
using UTB.Nemocnice.Application.ViewModels;
using UTB.Nemocnice.Domain.Entities;
using UTB.Nemocnice.Domain.Entities.Enums;

namespace UTB.Nemocnice.Web.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly IProfileAppService _profileAppService;
        private readonly IDepartmentAppService _departmentAppService;

        public ProfileController(
            IProfileAppService profileAppService,
            IDepartmentAppService departmentAppService)
        {
            _profileAppService = profileAppService;
            _departmentAppService = departmentAppService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            if (!TryGetCurrentUserId(out int userId))
            {
                return Challenge();
            }

            var model = await _profileAppService.GetProfileAsync(userId);
            if (model == null)
            {
                return NotFound();
            }

            if (model.Role == Roles.Doctor)
            {
                await SetDepartmentsSelectList(model.DepartmentId);
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(ProfileViewModel model)
        {
            if (!TryGetCurrentUserId(out int userId))
            {
                return Challenge();
            }

            if (model.DoctorId.HasValue)
            {
                if (string.IsNullOrWhiteSpace(model.Specialization))
                {
                    ModelState.AddModelError(nameof(model.Specialization), "Specializace je povinná.");
                }
                if (!model.DepartmentId.HasValue)
                {
                    ModelState.AddModelError(nameof(model.DepartmentId), "Vyberte oddělení.");
                }
            }

            if (model.PatientId.HasValue)
            {
                if (!model.BirthDate.HasValue)
                {
                    ModelState.AddModelError(nameof(model.BirthDate), "Datum narození je povinné.");
                }
                if (string.IsNullOrWhiteSpace(model.InsuranceNumber))
                {
                    ModelState.AddModelError(nameof(model.InsuranceNumber), "Číslo pojištěnce je povinné.");
                }
            }

            if (ModelState.IsValid)
            {
                string[]? errors = await _profileAppService.UpdateProfileAsync(userId, model);
                if (errors == null || errors.Length == 0)
                {
                    TempData["SuccessMessage"] = "Vaše údaje byly úspěšně uloženy.";
                    return RedirectToAction(nameof(Index));
                }

                foreach (string error in errors)
                {
                    ModelState.AddModelError(string.Empty, error);
                }
            }

            if (model.Role == Roles.Doctor)
            {
                await SetDepartmentsSelectList(model.DepartmentId);
            }

            return View(model);
        }

        private bool TryGetCurrentUserId(out int userId)
        {
            string? idValue = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(idValue, out userId);
        }

        private async Task SetDepartmentsSelectList(int? selectedDepartmentId = null)
        {
            var departments = await _departmentAppService.SelectAll();
            ViewBag.Departments = new SelectList(departments, nameof(Department.Id), nameof(Department.Name), selectedDepartmentId);
        }
    }
}