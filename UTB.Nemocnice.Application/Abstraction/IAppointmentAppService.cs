using System.Collections.Generic;
using System.Threading.Tasks;
using UTB.Nemocnice.Domain.Entities;

namespace UTB.Nemocnice.Application.Abstraction
{
    public interface IAppointmentAppService
    {
        Task<IEnumerable<Appointment>> SelectAll();
        Task<Appointment?> SelectById(int id);
        Task Create(Appointment appointment);
        Task<bool> Edit(Appointment appointment);
        Task<bool> Delete(int id);
    }
}