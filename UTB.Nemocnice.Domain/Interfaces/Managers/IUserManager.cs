using System.Collections.Generic;
using System.Threading.Tasks;
using UTB.Nemocnice.Domain.Entities.Enums;

namespace UTB.Nemocnice.Domain.Interfaces.Managers
{
    public interface IUserManager
    {
        Task<IList<(IUser User, Roles Role)>> GetAllWithRolesAsync();
        Task<(IUser User, Roles Role)?> GetByIdWithRoleAsync(int id);
        Task<string[]?> UpdateUserAndRoleAsync(IUser user, Roles newRole);
        Task<string[]?> UpdateProfileAsync(IUser user);
        Task<string[]?> DeleteUserAsync(int id);
    }
}