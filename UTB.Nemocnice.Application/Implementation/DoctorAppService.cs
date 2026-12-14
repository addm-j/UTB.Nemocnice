using System.Collections.Generic;
using System.Threading.Tasks;
using UTB.Nemocnice.Application.Abstraction;
using UTB.Nemocnice.Domain.Entities;
using UTB.Nemocnice.Domain.Interfaces.Repository;

namespace UTB.Nemocnice.Application.Implementation
{
    public class DoctorAppService : IDoctorAppService
    {
        private readonly IDoctorRepository _doctorRepository;

        public DoctorAppService(IDoctorRepository doctorRepository)
        {
            _doctorRepository = doctorRepository;
        }

        public async Task<IEnumerable<Doctor>> SelectAll()
        {
            return await _doctorRepository.GetAllWithDepartmentAsync();
        }

        public async Task<Doctor?> SelectByUserId(int userId)
        {
            return await _doctorRepository.GetByUserIdAsync(userId);
        }

        public async Task<Doctor?> SelectById(int id)
        {
            return await _doctorRepository.GetByIdAsync(id);
        }

        public async Task Create(Doctor doctor)
        {
            await _doctorRepository.AddAsync(doctor);
            await _doctorRepository.SaveChangesAsync();
        }

        public async Task<bool> Edit(Doctor doctor)
        {
            var existing = await _doctorRepository.GetByIdAsync(doctor.Id);
            if (existing == null)
            {
                return false;
            }

            existing.FirstName = doctor.FirstName;
            existing.LastName = doctor.LastName;
            existing.Specialization = doctor.Specialization;
            existing.DepartmentId = doctor.DepartmentId;

            return await _doctorRepository.SaveChangesAsync();
        }

        public async Task<bool> Delete(int id)
        {
            var doctor = await _doctorRepository.GetByIdAsync(id);
            if (doctor != null)
            {
                _doctorRepository.Delete(doctor);
                return await _doctorRepository.SaveChangesAsync();
            }
            return false;
        }
    }
}