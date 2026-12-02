using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using UTB.Nemocnice.Domain.Entities;
using UTB.Nemocnice.Domain.Interfaces.Repository;
using UTB.Nemocnice.Infrastructure.Database;

namespace UTB.Nemocnice.Infrastructure.Repository
{
    public class DoctorRepository : Repository<Doctor>, IDoctorRepository
    {
        public DoctorRepository(NemocniceDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Doctor>> GetAllWithDepartmentAsync()
        {
            return await _context.Doctors
                .Include(d => d.Department)
                .ToListAsync();
        }
    }
}