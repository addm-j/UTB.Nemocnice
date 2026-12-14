using System.Collections.Generic;
using System.Threading.Tasks;
using UTB.Nemocnice.Domain.Entities;

namespace UTB.Nemocnice.Domain.Interfaces.Repository
{
    public interface IDoctorRepository : IRepository<Doctor>
    {
        Task<IEnumerable<Doctor>> GetAllWithDepartmentAsync();
        Task<Doctor?> GetByUserIdAsync(int userId);
    }
}