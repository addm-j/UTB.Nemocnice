using System.Collections.Generic;
using System.Threading.Tasks;
using UTB.Nemocnice.Application.Abstraction;
using UTB.Nemocnice.Domain.Entities;
using UTB.Nemocnice.Domain.Interfaces.Repository;

namespace UTB.Nemocnice.Application.Implementation
{
    public class VaccinationAppService : IVaccinationAppService
    {
        private readonly IVaccinationRepository _vaccinationRepository;

        public VaccinationAppService(IVaccinationRepository vaccinationRepository)
        {
            _vaccinationRepository = vaccinationRepository;
        }

        public async Task<IEnumerable<Vaccination>> SelectAll()
        {
            return await _vaccinationRepository.GetAllWithPatientAsync();
        }

        public async Task<Vaccination?> SelectById(int id)
        {
            return await _vaccinationRepository.GetByIdAsync(id);
        }

        public async Task Create(Vaccination vaccination)
        {
            await _vaccinationRepository.AddAsync(vaccination);
            await _vaccinationRepository.SaveChangesAsync();
        }

        public async Task<bool> Edit(Vaccination vaccination)
        {
            var existing = await _vaccinationRepository.GetByIdAsync(vaccination.Id);
            if (existing == null)
            {
                return false;
            }

            existing.PatientId = vaccination.PatientId;
            existing.VaccineName = vaccination.VaccineName;
            existing.DateGiven = vaccination.DateGiven;
            existing.NextDoseDate = vaccination.NextDoseDate;

            return await _vaccinationRepository.SaveChangesAsync();
        }

        public async Task<bool> Delete(int id)
        {
            var vaccination = await _vaccinationRepository.GetByIdAsync(id);
            if (vaccination != null)
            {
                _vaccinationRepository.Delete(vaccination);
                return await _vaccinationRepository.SaveChangesAsync();
            }
            return false;
        }

        public async Task<IEnumerable<Vaccination>> SelectByPatientId(int patientId)
        {
            return await _vaccinationRepository.GetByPatientIdAsync(patientId);
        }
    }
}