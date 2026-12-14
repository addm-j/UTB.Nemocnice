using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UTB.Nemocnice.Application.Abstraction;
using UTB.Nemocnice.Domain.Entities;
using UTB.Nemocnice.Domain.Entities.Enums;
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

        public async Task<IEnumerable<Appointment>> SelectAvailable(int? departmentId = null, int? doctorId = null, AppointmentType? type = null)
        {
            var available = await _appointmentRepository.GetAvailableAsync();

            if (departmentId.HasValue)
            {
                available = available.Where(a => a.Doctor != null && a.Doctor.DepartmentId == departmentId.Value);
            }

            if (doctorId.HasValue)
            {
                available = available.Where(a => a.DoctorId == doctorId.Value);
            }

            if (type.HasValue)
            {
                available = available.Where(a => a.Type == type.Value);
            }

            return available.ToList();
        }

        public async Task<IEnumerable<Appointment>> SelectByPatientId(int patientId)
        {
            return await _appointmentRepository.GetByPatientIdAsync(patientId);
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

        public async Task<string?> ReserveAsync(int appointmentId, int patientId)
        {
            var appointment = await _appointmentRepository.GetByIdAsync(appointmentId);
            if (appointment == null)
            {
                return "Vybraný termín nebyl nalezen.";
            }

            if (appointment.Status != AppointmentStatus.Volno || appointment.PatientId != null)
            {
                return "Tento termín již není volný.";
            }

            if (appointment.DateTime < DateTime.Now)
            {
                return "Nelze rezervovat termín v minulosti.";
            }

            appointment.PatientId = patientId;
            appointment.Status = AppointmentStatus.Rezervovano;

            bool saved = await _appointmentRepository.SaveChangesAsync();
            return saved ? null : "Rezervaci se nepodařilo uložit.";
        }

        public async Task<string?> CancelReservationAsync(int appointmentId, int patientId)
        {
            var appointment = await _appointmentRepository.GetByIdAsync(appointmentId);
            if (appointment == null || appointment.PatientId != patientId)
            {
                return "Rezervace nebyla nalezena.";
            }

            if (appointment.Status != AppointmentStatus.Rezervovano)
            {
                return "Tuto rezervaci již nelze zrušit.";
            }

            if (appointment.DateTime < DateTime.Now)
            {
                return "Proběhlý termín již nelze zrušit.";
            }

            appointment.PatientId = null;
            appointment.Status = AppointmentStatus.Volno;

            bool saved = await _appointmentRepository.SaveChangesAsync();
            return saved ? null : "Zrušení rezervace se nepodařilo uložit.";
        }
    }
}