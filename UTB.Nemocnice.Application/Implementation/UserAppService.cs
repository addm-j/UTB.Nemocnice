using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UTB.Nemocnice.Application.Abstraction;
using UTB.Nemocnice.Application.Records;
using UTB.Nemocnice.Application.ViewModels;
using UTB.Nemocnice.Domain.Entities;
using UTB.Nemocnice.Domain.Entities.Enums;
using UTB.Nemocnice.Domain.Interfaces.Managers;
using UTB.Nemocnice.Domain.Interfaces.Repository;

namespace UTB.Nemocnice.Application.Implementation
{
    public class UserAppService : IUserAppService
    {
        private readonly IUserManager _userManager;
        private readonly IDoctorRepository _doctorRepository;
        private readonly IPatientRepository _patientRepository;

        public UserAppService(
            IUserManager userManager,
            IDoctorRepository doctorRepository,
            IPatientRepository patientRepository)
        {
            _userManager = userManager;
            _doctorRepository = doctorRepository;
            _patientRepository = patientRepository;
        }

        public async Task<IList<UserViewModel>> SelectAll()
        {
            var usersWithRoles = await _userManager.GetAllWithRolesAsync();

            return usersWithRoles.Select(item => new UserViewModel
            {
                Id = item.User.Id,
                UserName = item.User.UserName ?? string.Empty,
                FirstName = item.User.FirstName ?? string.Empty,
                LastName = item.User.LastName ?? string.Empty,
                Email = item.User.Email ?? string.Empty,
                PhoneNumber = item.User.PhoneNumber,
                Role = item.Role
            }).ToList();
        }

        public async Task<EditUserViewModel?> SelectById(int id)
        {
            var item = await _userManager.GetByIdWithRoleAsync(id);
            if (item == null)
            {
                return null;
            }

            return new EditUserViewModel
            {
                Id = item.Value.User.Id,
                UserName = item.Value.User.UserName ?? string.Empty,
                FirstName = item.Value.User.FirstName ?? string.Empty,
                LastName = item.Value.User.LastName ?? string.Empty,
                Email = item.Value.User.Email ?? string.Empty,
                PhoneNumber = item.Value.User.PhoneNumber,
                Role = item.Value.Role
            };
        }

        public async Task<string[]?> Create(CreateUserViewModel model)
        {
            Patient? existingPatient = null;
            string? normalizedInsuranceNumber = model.InsuranceNumber?.Trim();

            if (model.Role == Roles.Patient && !string.IsNullOrWhiteSpace(normalizedInsuranceNumber))
            {
                existingPatient = await _patientRepository.GetByInsuranceNumberAsync(normalizedInsuranceNumber);
                if (existingPatient != null && existingPatient.UserId.HasValue)
                {
                    return new[] { "Pacient s tímto číslem pojištěnce již má založený uživatelský účet." };
                }
            }

            var userRecord = new UserRecord
            {
                UserName = model.UserName,
                FirstName = model.FirstName,
                LastName = model.LastName,
                Email = model.Email,
                PhoneNumber = model.PhoneNumber
            };

            string[]? errors = await _userManager.CreateUserWithRoleAsync(userRecord, model.Password, model.Role);
            if (errors != null && errors.Length > 0)
            {
                return errors;
            }

            if (model.Role == Roles.Doctor
                && !string.IsNullOrWhiteSpace(model.Specialization)
                && model.DepartmentId.HasValue)
            {
                var doctor = new Doctor
                {
                    FirstName = model.FirstName,
                    LastName = model.LastName,
                    Specialization = model.Specialization,
                    DepartmentId = model.DepartmentId.Value,
                    UserId = userRecord.Id
                };

                await _doctorRepository.AddAsync(doctor);
                await _doctorRepository.SaveChangesAsync();
            }
            else if (model.Role == Roles.Patient
                && model.BirthDate.HasValue
                && !string.IsNullOrWhiteSpace(normalizedInsuranceNumber))
            {
                if (existingPatient != null)
                {
                    existingPatient.FirstName = model.FirstName;
                    existingPatient.LastName = model.LastName;
                    existingPatient.BirthDate = model.BirthDate.Value;
                    existingPatient.UserId = userRecord.Id;
                }
                else
                {
                    var patient = new Patient
                    {
                        FirstName = model.FirstName,
                        LastName = model.LastName,
                        BirthDate = model.BirthDate.Value,
                        InsuranceNumber = normalizedInsuranceNumber,
                        UserId = userRecord.Id
                    };

                    await _patientRepository.AddAsync(patient);
                }

                await _patientRepository.SaveChangesAsync();
            }

            return null;
        }

        public async Task<string[]?> Edit(EditUserViewModel model)
        {
            var userRecord = new UserRecord
            {
                Id = model.Id,
                UserName = model.UserName,
                FirstName = model.FirstName,
                LastName = model.LastName,
                Email = model.Email,
                PhoneNumber = model.PhoneNumber
            };

            string[]? errors = await _userManager.UpdateUserAndRoleAsync(userRecord, model.Role);
            if (errors != null && errors.Length > 0)
            {
                return errors;
            }

            var doctor = await _doctorRepository.GetByUserIdAsync(model.Id);
            if (doctor != null)
            {
                doctor.FirstName = model.FirstName;
                doctor.LastName = model.LastName;
                await _doctorRepository.SaveChangesAsync();
            }

            var patient = await _patientRepository.GetByUserIdAsync(model.Id);
            if (patient != null)
            {
                patient.FirstName = model.FirstName;
                patient.LastName = model.LastName;
                await _patientRepository.SaveChangesAsync();
            }

            return null;
        }



        public async Task<string[]?> Delete(int id)
        {
            return await _userManager.DeleteUserAsync(id);
        }
    }
}