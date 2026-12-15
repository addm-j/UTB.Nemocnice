using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using UTB.Nemocnice.Application.Abstraction;
using UTB.Nemocnice.Application.ViewModels;
using UTB.Nemocnice.Web.Models;

namespace UTB.Nemocnice.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly IHomeService _homeService;

        public HomeController(IHomeService homeService)
        {
            _homeService = homeService;
        }

        public async Task<IActionResult> Index()
        {
            IndexViewModel viewModel = await _homeService.GetHomeIndexViewModel();
            return View(viewModel);
        }

        [HttpGet]
        public async Task<IActionResult> DepartmentDetail(int id)
        {
            var viewModel = await _homeService.GetDepartmentDetailViewModel(id);
            if (viewModel == null)
            {
                return NotFound();
            }

            return View(viewModel);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}