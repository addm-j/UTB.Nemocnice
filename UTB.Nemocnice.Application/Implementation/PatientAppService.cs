using System.Collections.Generic;
using System.Threading.Tasks;
using UTB.Nemocnice.Application.Abstraction;
using UTB.Nemocnice.Domain.Entities;
using UTB.Nemocnice.Domain.Interfaces.Repository;

namespace UTB.Nemocnice.Application.Implementation
{
    public class PatientAppService : IPatientAppService
    {
        private readonly IPatientRepository _patientRepository;

        public PatientAppService(IPatientRepository patientRepository)
        {
            _patientRepository = patientRepository;
        }

        public async Task<IEnumerable<Patient>> SelectAll()
        {
            return await _patientRepository.GetAllAsync();
        }

        public async Task<Patient?> SelectById(int id)
        {
            return await _patientRepository.GetByIdAsync(id);
        }

        public async Task<Patient?> SelectByUserId(int userId)
        {
            return await _patientRepository.GetByUserIdAsync(userId);
        }

        public async Task Create(Patient patient)
        {
            await _patientRepository.AddAsync(patient);
            await _patientRepository.SaveChangesAsync();
        }

        public async Task<bool> Edit(Patient patient)
        {
            var existing = await _patientRepository.GetByIdAsync(patient.Id);
            if (existing == null)
            {
                return false;
            }

            existing.FirstName = patient.FirstName;
            existing.LastName = patient.LastName;
            existing.BirthDate = patient.BirthDate;
            existing.InsuranceNumber = patient.InsuranceNumber;

            return await _patientRepository.SaveChangesAsync();
        }

        public async Task<bool> Delete(int id)
        {
            var patient = await _patientRepository.GetByIdAsync(id);
            if (patient != null)
            {
                _patientRepository.Delete(patient);
                return await _patientRepository.SaveChangesAsync();
            }
            return false;
        }
    }
}