using System.Threading.Tasks;
using UTB.Nemocnice.Application.Abstraction;
using UTB.Nemocnice.Application.Records;
using UTB.Nemocnice.Application.ViewModels;
using UTB.Nemocnice.Domain.Entities.Enums;
using UTB.Nemocnice.Domain.Interfaces.Managers;
using UTB.Nemocnice.Domain.Interfaces.Repository;

namespace UTB.Nemocnice.Application.Implementation
{
    public class ProfileAppService : IProfileAppService
    {
        private readonly IUserManager _userManager;
        private readonly IDoctorRepository _doctorRepository;
        private readonly IPatientRepository _patientRepository;

        public ProfileAppService(
            IUserManager userManager,
            IDoctorRepository doctorRepository,
            IPatientRepository patientRepository)
        {
            _userManager = userManager;
            _doctorRepository = doctorRepository;
            _patientRepository = patientRepository;
        }

        public async Task<ProfileViewModel?> GetProfileAsync(int userId)
        {
            var userWithRole = await _userManager.GetByIdWithRoleAsync(userId);
            if (userWithRole == null)
            {
                return null;
            }

            var (user, role) = userWithRole.Value;

            var model = new ProfileViewModel
            {
                UserName = user.UserName ?? string.Empty,
                Role = role,
                FirstName = user.FirstName ?? string.Empty,
                LastName = user.LastName ?? string.Empty,
                Email = user.Email ?? string.Empty,
                PhoneNumber = user.PhoneNumber
            };

            if (role == Roles.Doctor)
            {
                var doctor = await _doctorRepository.GetByUserIdAsync(userId);
                if (doctor != null)
                {
                    model.DoctorId = doctor.Id;
                    model.Specialization = doctor.Specialization;
                    model.DepartmentId = doctor.DepartmentId;
                }
            }
            else if (role == Roles.Patient)
            {
                var patient = await _patientRepository.GetByUserIdAsync(userId);
                if (patient != null)
                {
                    model.PatientId = patient.Id;
                    model.BirthDate = patient.BirthDate;
                    model.InsuranceNumber = patient.InsuranceNumber;
                }
            }

            return model;
        }

        public async Task<string[]?> UpdateProfileAsync(int userId, ProfileViewModel model)
        {
            var userRecord = new UserRecord
            {
                Id = userId,
                FirstName = model.FirstName,
                LastName = model.LastName,
                Email = model.Email,
                PhoneNumber = model.PhoneNumber
            };

            string[]? errors = await _userManager.UpdateProfileAsync(userRecord);
            if (errors != null && errors.Length > 0)
            {
                return errors;
            }

            var doctor = await _doctorRepository.GetByUserIdAsync(userId);
            if (doctor != null)
            {
                doctor.FirstName = model.FirstName;
                doctor.LastName = model.LastName;
                if (!string.IsNullOrWhiteSpace(model.Specialization))
                {
                    doctor.Specialization = model.Specialization;
                }
                if (model.DepartmentId.HasValue)
                {
                    doctor.DepartmentId = model.DepartmentId.Value;
                }
                await _doctorRepository.SaveChangesAsync();
            }

            var patient = await _patientRepository.GetByUserIdAsync(userId);
            if (patient != null)
            {
                patient.FirstName = model.FirstName;
                patient.LastName = model.LastName;
                if (model.BirthDate.HasValue)
                {
                    patient.BirthDate = model.BirthDate.Value;
                }
                if (!string.IsNullOrWhiteSpace(model.InsuranceNumber))
                {
                    patient.InsuranceNumber = model.InsuranceNumber;
                }
                await _patientRepository.SaveChangesAsync();
            }

            return null;
        }
    }
}