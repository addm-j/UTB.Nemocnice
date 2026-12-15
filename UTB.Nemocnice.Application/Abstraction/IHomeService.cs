using System.Threading.Tasks;
using UTB.Nemocnice.Application.ViewModels;

namespace UTB.Nemocnice.Application.Abstraction
{
    public interface IHomeService
    {
        Task<IndexViewModel> GetHomeIndexViewModel();
        Task<DepartmentDetailViewModel?> GetDepartmentDetailViewModel(int departmentId);
        Task<DoctorsViewModel> GetDoctorsViewModel(int? departmentId = null, string? searchQuery = null, bool onlyWithAvailableSlots = false);
    }
}