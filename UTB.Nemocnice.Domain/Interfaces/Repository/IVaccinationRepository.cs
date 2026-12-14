using System.Collections.Generic;
using System.Threading.Tasks;
using UTB.Nemocnice.Domain.Entities;

namespace UTB.Nemocnice.Domain.Interfaces.Repository
{
    public interface IVaccinationRepository : IRepository<Vaccination>
    {
        Task<IEnumerable<Vaccination>> GetAllWithPatientAsync();
        Task<IEnumerable<Vaccination>> GetByPatientIdAsync(int patientId);
    }
}