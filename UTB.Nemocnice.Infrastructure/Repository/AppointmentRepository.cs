using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using UTB.Nemocnice.Domain.Entities;
using UTB.Nemocnice.Domain.Interfaces.Repository;
using UTB.Nemocnice.Infrastructure.Database;

namespace UTB.Nemocnice.Infrastructure.Repository
{
    public class AppointmentRepository : Repository<Appointment>, IAppointmentRepository
    {
        public AppointmentRepository(NemocniceDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Appointment>> GetAllWithDetailsAsync()
        {
            return await _context.Appointments
                .Include(a => a.Doctor)
                .Include(a => a.Patient)
                .OrderBy(a => a.DateTime)
                .ToListAsync();
        }
    }
}