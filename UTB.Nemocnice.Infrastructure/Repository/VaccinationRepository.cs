using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using UTB.Nemocnice.Domain.Entities;
using UTB.Nemocnice.Domain.Interfaces.Repository;
using UTB.Nemocnice.Infrastructure.Database;

namespace UTB.Nemocnice.Infrastructure.Repository
{
    public class VaccinationRepository : Repository<Vaccination>, IVaccinationRepository
    {
        public VaccinationRepository(NemocniceDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Vaccination>> GetAllWithPatientAsync()
        {
            return await _context.Vaccinations
                .Include(v => v.Patient)
                .OrderByDescending(v => v.DateGiven)
                .ToListAsync();
        }

        public async Task<IEnumerable<Vaccination>> GetByPatientIdAsync(int patientId)
        {
            return await _context.Vaccinations
                .Where(v => v.PatientId == patientId)
                .OrderByDescending(v => v.DateGiven)
                .ToListAsync();
        }
    }
}