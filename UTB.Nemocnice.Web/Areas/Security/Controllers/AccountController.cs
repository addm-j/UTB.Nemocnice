using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UTB.Nemocnice.Application.Abstraction;
using UTB.Nemocnice.Application.ViewModels;
using UTB.Nemocnice.Domain.Entities.Enums;
using UTB.Nemocnice.Web.Controllers;

namespace UTB.Nemocnice.Web.Areas.Security.Controllers
{
    [Area("Security")]
    public class AccountController : Controller
    {
        private readonly IAccountService _accountService;

        public AccountController(IAccountService accountService)
        {
            _accountService = accountService;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel vm)
        {
            if (ModelState.IsValid)
            {
                bool isLogged = await _accountService.Login(vm);
                if (isLogged)
                {
                    return RedirectToAction(nameof(HomeController.Index), "Home", new { area = "" });
                }

                vm.LoginFailed = "Neplatné uživatelské jméno nebo heslo.";
                ModelState.AddModelError(string.Empty, vm.LoginFailed);
            }

            return View(vm);
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel vm)
        {
            if (ModelState.IsValid)
            {
                string[]? errors = await _accountService.Register(vm, Roles.Patient);
                if (errors == null || errors.Length == 0)
                {
                    return RedirectToAction(nameof(Login));
                }

                foreach (string error in errors)
                {
                    ModelState.AddModelError(string.Empty, error);
                }
            }

            return View(vm);
        }

        [Authorize]
        public async Task<IActionResult> Logout()
        {
            await _accountService.Logout();
            return RedirectToAction(nameof(HomeController.Index), "Home", new { area = "" });
        }
    }
}