using System.Linq;
using System.Threading.Tasks;
using UTB.Nemocnice.Application.Abstraction;
using UTB.Nemocnice.Application.ViewModels;
using UTB.Nemocnice.Domain.Interfaces.Repository;

namespace UTB.Nemocnice.Application.Implementation
{
    public class HomeService : IHomeService
    {
        private readonly IDepartmentAppService _departmentAppService;
        private readonly IDoctorAppService _doctorAppService;
        private readonly IDepartmentRepository _departmentRepository;
        private readonly IAppointmentAppService _appointmentAppService;

        public HomeService(
            IDepartmentAppService departmentAppService,
            IDoctorAppService doctorAppService,
            IDepartmentRepository departmentRepository,
            IAppointmentAppService appointmentAppService)
        {
            _departmentAppService = departmentAppService;
            _doctorAppService = doctorAppService;
            _departmentRepository = departmentRepository;
            _appointmentAppService = appointmentAppService;
        }

        public async Task<IndexViewModel> GetHomeIndexViewModel()
        {
            IndexViewModel viewModel = new IndexViewModel();

            var departments = await _departmentAppService.SelectAll();
            viewModel.Departments = departments.ToList();

            var doctors = await _doctorAppService.SelectAll();
            viewModel.Doctors = doctors.ToList();

            return viewModel;
        }

        public async Task<DepartmentDetailViewModel?> GetDepartmentDetailViewModel(int departmentId)
        {
            var department = await _departmentRepository.GetByIdWithDoctorsAsync(departmentId);
            if (department == null)
            {
                return null;
            }

            var availableAppointments = await _appointmentAppService.SelectAvailable(departmentId: departmentId);

            return new DepartmentDetailViewModel
            {
                Department = department,
                Doctors = department.Doctors
                    .OrderBy(d => d.LastName)
                    .ThenBy(d => d.FirstName)
                    .ToList(),
                AvailableAppointments = availableAppointments.ToList()
            };
        }
    }
}