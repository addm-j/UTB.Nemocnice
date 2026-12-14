using System.Collections.Generic;
using System.Threading.Tasks;
using UTB.Nemocnice.Application.Abstraction;
using UTB.Nemocnice.Domain.Entities;
using UTB.Nemocnice.Domain.Interfaces.Repository;

namespace UTB.Nemocnice.Application.Implementation
{
    public class MedicalRecordAppService : IMedicalRecordAppService
    {
        private readonly IMedicalRecordRepository _medicalRecordRepository;

        public MedicalRecordAppService(IMedicalRecordRepository medicalRecordRepository)
        {
            _medicalRecordRepository = medicalRecordRepository;
        }

        public async Task<IEnumerable<MedicalRecord>> SelectAll()
        {
            return await _medicalRecordRepository.GetAllWithDetailsAsync();
        }

        public async Task<MedicalRecord?> SelectById(int id)
        {
            return await _medicalRecordRepository.GetByIdAsync(id);
        }

        public async Task Create(MedicalRecord medicalRecord)
        {
            medicalRecord.Prescription ??= string.Empty;
            medicalRecord.Notes ??= string.Empty;

            await _medicalRecordRepository.AddAsync(medicalRecord);
            await _medicalRecordRepository.SaveChangesAsync();
        }

        public async Task<bool> Edit(MedicalRecord medicalRecord)
        {
            var existing = await _medicalRecordRepository.GetByIdAsync(medicalRecord.Id);
            if (existing == null)
            {
                return false;
            }

            existing.PatientId = medicalRecord.PatientId;
            existing.DoctorId = medicalRecord.DoctorId;
            existing.AppointmentId = medicalRecord.AppointmentId;
            existing.Date = medicalRecord.Date;
            existing.Diagnosis = medicalRecord.Diagnosis;
            existing.Prescription = medicalRecord.Prescription ?? string.Empty;
            existing.Notes = medicalRecord.Notes ?? string.Empty;

            return await _medicalRecordRepository.SaveChangesAsync();
        }

        public async Task<bool> Delete(int id)
        {
            var medicalRecord = await _medicalRecordRepository.GetByIdAsync(id);
            if (medicalRecord != null)
            {
                _medicalRecordRepository.Delete(medicalRecord);
                return await _medicalRecordRepository.SaveChangesAsync();
            }
            return false;
        }

        public async Task<IEnumerable<MedicalRecord>> SelectByPatientId(int patientId)
        {
            return await _medicalRecordRepository.GetByPatientIdAsync(patientId);
        }
    }
}