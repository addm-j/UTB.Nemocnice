using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UTB.Nemocnice.Application.Abstraction;
using UTB.Nemocnice.Application.ViewModels;
using UTB.Nemocnice.Domain.Entities.Enums;

namespace UTB.Nemocnice.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = nameof(Roles.Admin))]
    public class UserController : Controller
    {
        private readonly IUserAppService _userAppService;

        public UserController(IUserAppService userAppService)
        {
            _userAppService = userAppService;
        }

        [HttpGet]
        public async Task<IActionResult> Select()
        {
            var users = await _userAppService.SelectAll();
            return View(users);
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
    }
}