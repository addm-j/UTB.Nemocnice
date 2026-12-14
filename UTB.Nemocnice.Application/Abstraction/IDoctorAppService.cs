using System.Collections.Generic;
using System.Threading.Tasks;
using UTB.Nemocnice.Domain.Entities;

namespace UTB.Nemocnice.Application.Abstraction
{
    public interface IDoctorAppService
    {
        Task<IEnumerable<Doctor>> SelectAll();
        Task<Doctor?> SelectById(int id);
        Task Create(Doctor doctor);
        Task<bool> Edit(Doctor doctor);
        Task<bool> Delete(int id);
        Task<Doctor?> SelectByUserId(int userId);
    }
}