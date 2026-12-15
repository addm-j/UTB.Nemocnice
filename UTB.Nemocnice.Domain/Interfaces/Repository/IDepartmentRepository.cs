using System.Threading.Tasks;
using UTB.Nemocnice.Domain.Entities;

namespace UTB.Nemocnice.Domain.Interfaces.Repository
{
    public interface IDepartmentRepository : IRepository<Department>
    {
        Task<Department?> GetByIdWithDoctorsAsync(int id);
    }
}