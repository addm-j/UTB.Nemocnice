using System.Collections.Generic;
using System.Threading.Tasks;
using UTB.Nemocnice.Domain.Entities;

namespace UTB.Nemocnice.Application.Abstraction
{
    public interface IPatientAppService
    {
        Task<IEnumerable<Patient>> SelectAll();
        Task<Patient?> SelectById(int id);
        Task Create(Patient patient);
        Task<bool> Edit(Patient patient);
        Task<bool> Delete(int id);

        Task<Patient?> SelectByUserId(int userId);
    }
}