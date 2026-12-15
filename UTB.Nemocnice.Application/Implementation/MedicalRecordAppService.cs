using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using UTB.Nemocnice.Application.Abstraction;
using UTB.Nemocnice.Application.ViewModels;
using UTB.Nemocnice.Domain.Entities;
using UTB.Nemocnice.Domain.Interfaces.Repository;
using UTB.Nemocnice.Domain.Storage;

namespace UTB.Nemocnice.Application.Implementation
{
    public class MedicalRecordAppService : IMedicalRecordAppService
    {
        private const string AttachmentsFolder = "uploads/medical-records";

        private readonly IMedicalRecordRepository _medicalRecordRepository;
        private readonly IFileStorage _fileStorage;

        public MedicalRecordAppService(
            IMedicalRecordRepository medicalRecordRepository,
            IFileStorage fileStorage)
        {
            _medicalRecordRepository = medicalRecordRepository;
            _fileStorage = fileStorage;
        }

        public async Task<IEnumerable<MedicalRecord>> SelectAll()
        {
            return await _medicalRecordRepository.GetAllWithDetailsAsync();
        }

        public async Task<MedicalRecordViewModel?> SelectViewModelById(int id)
        {
            var record = await _medicalRecordRepository.GetByIdAsync(id);
            if (record == null)
            {
                return null;
            }

            return new MedicalRecordViewModel
            {
                Id = record.Id,
                PatientId = record.PatientId,
                DoctorId = record.DoctorId,
                AppointmentId = record.AppointmentId,
                Date = record.Date,
                Diagnosis = record.Diagnosis,
                Prescription = record.Prescription,
                Notes = record.Notes,
                AttachmentPath = record.AttachmentPath,
                AttachmentFileName = record.AttachmentFileName
            };
        }

        public async Task Create(MedicalRecordViewModel model)
        {
            var medicalRecord = new MedicalRecord
            {
                PatientId = model.PatientId,
                DoctorId = model.DoctorId,
                AppointmentId = model.AppointmentId,
                Date = model.Date,
                Diagnosis = model.Diagnosis,
                Prescription = model.Prescription ?? string.Empty,
                Notes = model.Notes ?? string.Empty
            };

            if (model.Attachment != null && model.Attachment.Length > 0)
            {
                medicalRecord.AttachmentPath = await _fileStorage.SaveFileAsync(model.Attachment, AttachmentsFolder);
                medicalRecord.AttachmentFileName = Path.GetFileName(model.Attachment.FileName);
            }

            await _medicalRecordRepository.AddAsync(medicalRecord);
            await _medicalRecordRepository.SaveChangesAsync();
        }

        public async Task<bool> Edit(MedicalRecordViewModel model)
        {
            var existing = await _medicalRecordRepository.GetByIdAsync(model.Id);
            if (existing == null)
            {
                return false;
            }

            existing.PatientId = model.PatientId;
            existing.DoctorId = model.DoctorId;
            existing.AppointmentId = model.AppointmentId;
            existing.Date = model.Date;
            existing.Diagnosis = model.Diagnosis;
            existing.Prescription = model.Prescription ?? string.Empty;
            existing.Notes = model.Notes ?? string.Empty;

            if (model.Attachment != null && model.Attachment.Length > 0)
            {
                _fileStorage.DeleteFile(existing.AttachmentPath);
                existing.AttachmentPath = await _fileStorage.SaveFileAsync(model.Attachment, AttachmentsFolder);
                existing.AttachmentFileName = Path.GetFileName(model.Attachment.FileName);
            }
            else if (model.RemoveAttachment)
            {
                _fileStorage.DeleteFile(existing.AttachmentPath);
                existing.AttachmentPath = null;
                existing.AttachmentFileName = null;
            }

            return await _medicalRecordRepository.SaveChangesAsync();
        }

        public async Task<bool> Delete(int id)
        {
            var medicalRecord = await _medicalRecordRepository.GetByIdAsync(id);
            if (medicalRecord != null)
            {
                _fileStorage.DeleteFile(medicalRecord.AttachmentPath);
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