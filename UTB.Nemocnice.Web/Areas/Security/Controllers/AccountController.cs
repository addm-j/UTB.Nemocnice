using Microsoft.AspNetCore.Mvc;
using UTB.Nemocnice.Application.ViewModels;

namespace UTB.Nemocnice.Web.Areas.Security.Controllers
{
    [Area("Security")]
    public class AccountController : Controller
    {
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }
    }
}
