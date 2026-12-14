using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using UTB.Nemocnice.Application.Abstraction;
using UTB.Nemocnice.Application.ViewModels;
using UTB.Nemocnice.Domain.Entities;
using UTB.Nemocnice.Domain.Entities.Enums;

namespace UTB.Nemocnice.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = nameof(Roles.Admin))]
    public class UserController : Controller
    {
        private readonly IUserAppService _userAppService;
        private readonly IDepartmentAppService _departmentAppService;

        public UserController(IUserAppService userAppService, IDepartmentAppService departmentAppService)
        {
            _userAppService = userAppService;
            _departmentAppService = departmentAppService;
        }

        [HttpGet]
        public async Task<IActionResult> Select()
        {
            var users = await _userAppService.SelectAll();
            return View(users);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await SetDepartmentsSelectList();
            return View(new CreateUserViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateUserViewModel model)
        {
            if (model.Role == Roles.Doctor)
            {
                if (string.IsNullOrWhiteSpace(model.Specialization))
                {
                    ModelState.AddModelError(nameof(model.Specialization), "Specializace je pro roli Lékař povinná.");
                }
                if (!model.DepartmentId.HasValue)
                {
                    ModelState.AddModelError(nameof(model.DepartmentId), "Vyberte oddělení lékaře.");
                }
            }
            else if (model.Role == Roles.Patient)
            {
                if (!model.BirthDate.HasValue)
                {
                    ModelState.AddModelError(nameof(model.BirthDate), "Datum narození je pro roli Pacient povinné.");
                }
                if (string.IsNullOrWhiteSpace(model.InsuranceNumber))
                {
                    ModelState.AddModelError(nameof(model.InsuranceNumber), "Číslo pojištěnce je pro roli Pacient povinné.");
                }
            }

            if (ModelState.IsValid)
            {
                string[]? errors = await _userAppService.Create(model);
                if (errors == null || errors.Length == 0)
                {
                    TempData["SuccessMessage"] = $"Uživatel „{model.UserName}“ byl úspěšně vytvořen.";
                    return RedirectToAction(nameof(Select));
                }

                foreach (string error in errors)
                {
                    ModelState.AddModelError(string.Empty, error);
                }
            }

            await SetDepartmentsSelectList(model.DepartmentId);
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var model = await _userAppService.SelectById(id);
            if (model == null)
            {
                return NotFound();
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditUserViewModel model)
        {
            if (ModelState.IsValid)
            {
                if (IsCurrentUser(model.Id) && model.Role != Roles.Admin)
                {
                    ModelState.AddModelError(nameof(model.Role), "Nemůžete odebrat roli Administrátor svému vlastnímu účtu.");
                    return View(model);
                }

                string[]? errors = await _userAppService.Edit(model);
                if (errors == null || errors.Length == 0)
                {
                    return RedirectToAction(nameof(Select));
                }

                foreach (string error in errors)
                {
                    ModelState.AddModelError(string.Empty, error);
                }
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            if (IsCurrentUser(id))
            {
                TempData["ErrorMessage"] = "Nemůžete smazat svůj vlastní přihlášený účet.";
                return RedirectToAction(nameof(Select));
            }

            string[]? errors = await _userAppService.Delete(id);
            if (errors != null && errors.Length > 0)
            {
                TempData["ErrorMessage"] = string.Join(" ", errors);
            }

            return RedirectToAction(nameof(Select));
        }

        private bool IsCurrentUser(int userId)
        {
            string? currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(currentUserId, out int parsedId) && parsedId == userId;
        }

        private async Task SetDepartmentsSelectList(int? selectedDepartmentId = null)
        {
            var departments = await _departmentAppService.SelectAll();
            ViewBag.Departments = new SelectList(departments, nameof(Department.Id), nameof(Department.Name), selectedDepartmentId);
        }
    }
}