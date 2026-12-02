using System.Collections.Generic;
using System.Threading.Tasks;
using UTB.Nemocnice.Domain.Entities;

namespace UTB.Nemocnice.Application.Abstraction
{
    public interface IDepartmentAppService
    {
        Task<IEnumerable<Department>> SelectAll();
        Task<Department?> SelectById(int id);
        Task Create(Department department);
        Task<bool> Edit(Department department);
        Task<bool> Delete(int id);
    }
}
