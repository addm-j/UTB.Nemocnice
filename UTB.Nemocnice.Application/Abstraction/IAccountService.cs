using UTB.Nemocnice.Application.ViewModels;
using UTB.Nemocnice.Domain.Entities.Enums;

namespace UTB.Nemocnice.Application.Abstraction
{
    public interface IAccountService
    {
        Task<bool> Login(LoginViewModel vm);
        Task Logout();
        Task<string[]?> Register(RegisterViewModel vm, Roles role = Roles.Patient);
    }
}