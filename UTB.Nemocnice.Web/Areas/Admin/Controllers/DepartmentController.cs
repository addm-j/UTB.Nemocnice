using Microsoft.AspNetCore.Mvc;
using UTB.Nemocnice.Domain.Interfaces.Repository;
using System.Threading.Tasks;

namespace UTB.Nemocnice.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class DepartmentController : Controller
    {
        private readonly IDepartmentRepository _departmentRepository;

        public DepartmentController(IDepartmentRepository departmentRepository)
        {
            _departmentRepository = departmentRepository;
        }

        public async Task<IActionResult> Select()
        {
            var departments = await _departmentRepository.GetAllAsync();
            return View(departments);
        }
    }
}
