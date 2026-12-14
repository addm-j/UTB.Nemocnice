using System.Threading.Tasks;
using UTB.Nemocnice.Domain.Entities;

namespace UTB.Nemocnice.Domain.Interfaces.Repository
{
    public interface IPatientRepository : IRepository<Patient>
    {
        Task<Patient?> GetByUserIdAsync(int userId);
        Task<Patient?> GetByInsuranceNumberAsync(string insuranceNumber);
    }
}