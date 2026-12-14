using System.Collections.Generic;
using System.Threading.Tasks;
using UTB.Nemocnice.Domain.Entities;

namespace UTB.Nemocnice.Application.Abstraction
{
    public interface IVaccinationAppService
    {
        Task<IEnumerable<Vaccination>> SelectAll();
        Task<Vaccination?> SelectById(int id);
        Task Create(Vaccination vaccination);
        Task<bool> Edit(Vaccination vaccination);
        Task<bool> Delete(int id);
        Task<IEnumerable<Vaccination>> SelectByPatientId(int patientId);
    }
}