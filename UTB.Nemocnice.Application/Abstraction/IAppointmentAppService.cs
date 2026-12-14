using System.Collections.Generic;
using System.Threading.Tasks;
using UTB.Nemocnice.Domain.Entities;
using UTB.Nemocnice.Domain.Entities.Enums;

namespace UTB.Nemocnice.Application.Abstraction
{
    public interface IAppointmentAppService
    {
        Task<IEnumerable<Appointment>> SelectAll();
        Task<IEnumerable<Appointment>> SelectAvailable(int? departmentId = null, int? doctorId = null, AppointmentType? type = null);
        Task<IEnumerable<Appointment>> SelectByPatientId(int patientId);
        Task<Appointment?> SelectById(int id);
        Task Create(Appointment appointment);
        Task<bool> Edit(Appointment appointment);
        Task<bool> Delete(int id);
        Task<string?> ReserveAsync(int appointmentId, int patientId);
        Task<string?> CancelReservationAsync(int appointmentId, int patientId);
    }
}