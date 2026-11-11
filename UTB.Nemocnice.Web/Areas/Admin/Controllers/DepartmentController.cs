using Microsoft.AspNetCore.Mvc;
using UTB.Nemocnice.Application.Abstraction;
using UTB.Nemocnice.Domain.Entities;
using System.Threading.Tasks;

namespace UTB.Nemocnice.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class DepartmentController : Controller
    {
        private readonly IDepartmentAppService _departmentAppService;

        public DepartmentController(IDepartmentAppService departmentAppService)
        {
            _departmentAppService = departmentAppService;
        }

        public async Task<IActionResult> Select()
        {
            var departments = await _departmentAppService.SelectAll();
            return View(departments);
        }
    }
}
