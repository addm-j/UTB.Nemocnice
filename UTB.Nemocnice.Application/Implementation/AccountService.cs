using System.Threading.Tasks;
using UTB.Nemocnice.Application.Abstraction;
using UTB.Nemocnice.Application.Records;
using UTB.Nemocnice.Application.ViewModels;
using UTB.Nemocnice.Domain.Entities;
using UTB.Nemocnice.Domain.Entities.Enums;
using UTB.Nemocnice.Domain.Entities.Interfaces.Managers;
using UTB.Nemocnice.Domain.Interfaces.Repository;

namespace UTB.Nemocnice.Application.Implementation
{
    public class AccountService : IAccountService
    {
        private readonly IAccountManager _accountManager;
        private readonly IPatientRepository _patientRepository;

        public AccountService(IAccountManager accountManager, IPatientRepository patientRepository)
        {
            _accountManager = accountManager;
            _patientRepository = patientRepository;
        }

        public async Task<bool> Login(LoginViewModel vm)
        {
            return await _accountManager.Login(vm.Username, vm.Password, vm.RememberMe);
        }

        public async Task Logout()
        {
            await _accountManager.Logout();
        }

        public async Task<string[]?> Register(RegisterViewModel vm, Roles role = Roles.Patient)
        {
            string normalizedInsuranceNumber = vm.InsuranceNumber.Trim();
            Patient? existingPatient = null;

            if (role == Roles.Patient)
            {
                existingPatient = await _patientRepository.GetByInsuranceNumberAsync(normalizedInsuranceNumber);
                if (existingPatient != null && existingPatient.UserId.HasValue)
                {
                    return new[] { "Pacient s tímto číslem pojištěnce již má založený uživatelský účet." };
                }
            }

            UserRecord user = new UserRecord
            {
                UserName = vm.Username,
                Email = vm.Email,
                FirstName = vm.FirstName,
                LastName = vm.LastName
            };

            string[]? errors = await _accountManager.Register(user, vm.Password, role);

            if ((errors == null || errors.Length == 0) && role == Roles.Patient)
            {
                if (existingPatient != null)
                {
                    existingPatient.FirstName = vm.FirstName;
                    existingPatient.LastName = vm.LastName;
                    existingPatient.BirthDate = vm.BirthDate;
                    existingPatient.UserId = user.Id;
                }
                else
                {
                    Patient patient = new Patient
                    {
                        FirstName = vm.FirstName,
                        LastName = vm.LastName,
                        BirthDate = vm.BirthDate,
                        InsuranceNumber = normalizedInsuranceNumber,
                        UserId = user.Id
                    };

                    await _patientRepository.AddAsync(patient);
                }

                await _patientRepository.SaveChangesAsync();
            }

            return errors;
        }
    }
}