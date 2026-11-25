using UTB.Nemocnice.Domain.Entities.Enums;
using UTB.Nemocnice.Domain.Interfaces;

namespace UTB.Nemocnice.Domain.Entities.Interfaces.Managers
{
    public interface IAccountManager
    {
        Task<bool> Login(string username, string password, bool rememberMe);
        Task Logout();
        Task<string[]?> Register(IUser user, string password, Roles role);
    }
}