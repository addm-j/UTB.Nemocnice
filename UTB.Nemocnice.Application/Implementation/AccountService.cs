using UTB.Nemocnice.Application.Abstraction;
using UTB.Nemocnice.Application.Records;
using UTB.Nemocnice.Application.ViewModels;
using UTB.Nemocnice.Domain.Entities.Enums;
using UTB.Nemocnice.Domain.Entities.Interfaces.Managers;

namespace UTB.Nemocnice.Application.Implementation
{
    public class AccountService : IAccountService
    {
        private readonly IAccountManager _accountManager;

        public AccountService(IAccountManager accountManager)
        {
            _accountManager = accountManager;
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
            UserRecord user = new UserRecord
            {
                UserName = vm.Username,
                Email = vm.Email,
                FirstName = vm.FirstName,
                LastName = vm.LastName
            };

            return await _accountManager.Register(user, vm.Password, role);
        }
    }
}