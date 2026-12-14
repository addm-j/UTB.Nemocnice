using System.Collections.Generic;
using System.Threading.Tasks;
using UTB.Nemocnice.Application.Abstraction;
using UTB.Nemocnice.Domain.Entities;
using UTB.Nemocnice.Domain.Interfaces.Managers;
using UTB.Nemocnice.Domain.Interfaces.Repository;

namespace UTB.Nemocnice.Application.Implementation
{
    public class PatientAppService : IPatientAppService
    {
        private readonly IPatientRepository _patientRepository;
        private readonly IUserManager _userManager;

        public PatientAppService(IPatientRepository patientRepository, IUserManager userManager)
        {
            _patientRepository = patientRepository;
            _userManager = userManager;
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

            if (patient.UserId.HasValue)
            {
                await _userManager.UpdateUserNameFieldsAsync(patient.UserId.Value, patient.FirstName, patient.LastName);
            }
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
            existing.UserId = patient.UserId;

            bool saved = await _patientRepository.SaveChangesAsync();

            if (saved && existing.UserId.HasValue)
            {
                await _userManager.UpdateUserNameFieldsAsync(existing.UserId.Value, existing.FirstName, existing.LastName);
            }

            return saved;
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