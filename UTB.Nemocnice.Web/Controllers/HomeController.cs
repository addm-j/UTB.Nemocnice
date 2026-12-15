using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Diagnostics;
using UTB.Nemocnice.Application.Abstraction;
using UTB.Nemocnice.Application.ViewModels;
using UTB.Nemocnice.Domain.Entities;
using UTB.Nemocnice.Web.Models;

namespace UTB.Nemocnice.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly IHomeService _homeService;
        private readonly IDepartmentAppService _departmentAppService;

        public HomeController(IHomeService homeService, IDepartmentAppService departmentAppService)
        {
            _homeService = homeService;
            _departmentAppService = departmentAppService;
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

        [HttpGet]
        public async Task<IActionResult> Doctors(int? selectedDepartmentId, string? searchQuery, bool onlyWithAvailableSlots = false)
        {
            var departments = await _departmentAppService.SelectAll();
            ViewBag.Departments = new SelectList(departments, nameof(Department.Id), nameof(Department.Name), selectedDepartmentId);

            var viewModel = await _homeService.GetDoctorsViewModel(selectedDepartmentId, searchQuery, onlyWithAvailableSlots);
            return View(viewModel);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        [HttpGet]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult HandleStatusCode(int code)
        {
            if (code == 404)
            {
                return View("NotFound");
            }

            return View("Error", new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}