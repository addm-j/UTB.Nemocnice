using System.Collections.Generic;
using System.Threading.Tasks;
using UTB.Nemocnice.Application.Abstraction;
using UTB.Nemocnice.Domain.Entities;
using UTB.Nemocnice.Domain.Interfaces.Repository;

namespace UTB.Nemocnice.Application.Implementation
{
    public class AppointmentAppService : IAppointmentAppService
    {
        private readonly IAppointmentRepository _appointmentRepository;

        public AppointmentAppService(IAppointmentRepository appointmentRepository)
        {
            _appointmentRepository = appointmentRepository;
        }

        public async Task<IEnumerable<Appointment>> SelectAll()
        {
            return await _appointmentRepository.GetAllWithDetailsAsync();
        }

        public async Task<Appointment?> SelectById(int id)
        {
            return await _appointmentRepository.GetByIdAsync(id);
        }

        public async Task Create(Appointment appointment)
        {
            await _appointmentRepository.AddAsync(appointment);
            await _appointmentRepository.SaveChangesAsync();
        }

        public async Task<bool> Edit(Appointment appointment)
        {
            var existing = await _appointmentRepository.GetByIdAsync(appointment.Id);
            if (existing == null)
            {
                return false;
            }

            existing.DateTime = appointment.DateTime;
            existing.DoctorId = appointment.DoctorId;
            existing.PatientId = appointment.PatientId;
            existing.Type = appointment.Type;
            existing.Status = appointment.Status;

            return await _appointmentRepository.SaveChangesAsync();
        }

        public async Task<bool> Delete(int id)
        {
            var appointment = await _appointmentRepository.GetByIdAsync(id);
            if (appointment != null)
            {
                _appointmentRepository.Delete(appointment);
                return await _appointmentRepository.SaveChangesAsync();
            }
            return false;
        }
    }
}