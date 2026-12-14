using System.Collections.Generic;
using System.Threading.Tasks;
using UTB.Nemocnice.Domain.Entities;

namespace UTB.Nemocnice.Domain.Interfaces.Repository
{
    public interface IAppointmentRepository : IRepository<Appointment>
    {
        Task<IEnumerable<Appointment>> GetAllWithDetailsAsync();
        Task<IEnumerable<Appointment>> GetAvailableAsync();
        Task<IEnumerable<Appointment>> GetByPatientIdAsync(int patientId);
    }
}