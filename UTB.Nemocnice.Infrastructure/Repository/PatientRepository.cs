using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using UTB.Nemocnice.Domain.Entities;
using UTB.Nemocnice.Domain.Interfaces.Repository;
using UTB.Nemocnice.Infrastructure.Database;

namespace UTB.Nemocnice.Infrastructure.Repository
{
    public class PatientRepository : Repository<Patient>, IPatientRepository
    {
        public PatientRepository(NemocniceDbContext context) : base(context)
        {
        }

        public async Task<Patient?> GetByUserIdAsync(int userId)
        {
            return await _context.Patients
                .FirstOrDefaultAsync(p => p.UserId == userId);
        }

        public async Task<Patient?> GetByInsuranceNumberAsync(string insuranceNumber)
        {
            string normalized = insuranceNumber.Trim();
            return await _context.Patients
                .FirstOrDefaultAsync(p => p.InsuranceNumber == normalized);
        }
    }
}