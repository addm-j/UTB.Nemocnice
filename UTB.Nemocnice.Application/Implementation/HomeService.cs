using System.Linq;
using System.Threading.Tasks;
using UTB.Nemocnice.Application.Abstraction;
using UTB.Nemocnice.Application.ViewModels;

namespace UTB.Nemocnice.Application.Implementation
{
    public class HomeService : IHomeService
    {
        private readonly IDepartmentAppService _departmentAppService;
        private readonly IDoctorAppService _doctorAppService;

        public HomeService(IDepartmentAppService departmentAppService, IDoctorAppService doctorAppService)
        {
            _departmentAppService = departmentAppService;
            _doctorAppService = doctorAppService;
        }

        public async Task<IndexViewModel> GetHomeIndexViewModel()
        {
            IndexViewModel viewModel = new IndexViewModel();

            // Počkáme na výsledek (await) a rovnou ho převedeme na IList (ToList())
            var departments = await _departmentAppService.SelectAll();
            viewModel.Departments = departments.ToList();

            var doctors = await _doctorAppService.SelectAll();
            viewModel.Doctors = doctors.ToList();

            return viewModel;
        }
    }
}