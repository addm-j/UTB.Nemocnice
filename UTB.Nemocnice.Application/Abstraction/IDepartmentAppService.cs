using System.Collections.Generic;
using System.Threading.Tasks;
using UTB.Nemocnice.Domain.Entities;

namespace UTB.Nemocnice.Application.Abstraction
{
    public interface IDepartmentAppService
    {
        Task<IEnumerable<Department>> SelectAll();
        Task Create(Department department);
        Task<bool> Delete(int id);
    }
}
