using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using UTB.Nemocnice.Domain.Entities;
using UTB.Nemocnice.Domain.Interfaces.Repository;
using UTB.Nemocnice.Infrastructure.Database;

namespace UTB.Nemocnice.Infrastructure.Repository
{
    public class MedicalRecordRepository : Repository<MedicalRecord>, IMedicalRecordRepository
    {
        public MedicalRecordRepository(NemocniceDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<MedicalRecord>> GetAllWithDetailsAsync()
        {
            return await _context.MedicalRecords
                .Include(m => m.Patient)
                .Include(m => m.Doctor!)
                    .ThenInclude(d => d.Department)
                .Include(m => m.Appointment)
                .OrderByDescending(m => m.Date)
                .ToListAsync();
        }

        public async Task<IEnumerable<MedicalRecord>> GetByPatientIdAsync(int patientId)
        {
            return await _context.MedicalRecords
                .Include(m => m.Doctor!)
                    .ThenInclude(d => d.Department)
                .Include(m => m.Appointment)
                .Where(m => m.PatientId == patientId)
                .OrderByDescending(m => m.Date)
                .ToListAsync();
        }
    }
}