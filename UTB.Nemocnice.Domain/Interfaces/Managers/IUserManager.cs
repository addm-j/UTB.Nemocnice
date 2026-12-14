using System.Collections.Generic;
using System.Threading.Tasks;
using UTB.Nemocnice.Domain.Entities.Enums;

namespace UTB.Nemocnice.Domain.Interfaces.Managers
{
    public interface IUserManager
    {
        Task<IList<(IUser User, Roles Role)>> GetAllWithRolesAsync();
        Task<(IUser User, Roles Role)?> GetByIdWithRoleAsync(int id);
        Task<string[]?> CreateUserWithRoleAsync(IUser user, string password, Roles role);
        Task<string[]?> UpdateUserAndRoleAsync(IUser user, Roles newRole);
        Task<string[]?> UpdateProfileAsync(IUser user);
        Task<string[]?> UpdateUserNameFieldsAsync(int userId, string firstName, string lastName);
        Task<string[]?> DeleteUserAsync(int id);
    }
}