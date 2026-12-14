using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UTB.Nemocnice.Application.Abstraction;
using UTB.Nemocnice.Application.Records;
using UTB.Nemocnice.Application.ViewModels;
using UTB.Nemocnice.Domain.Interfaces.Managers;

namespace UTB.Nemocnice.Application.Implementation
{
    public class UserAppService : IUserAppService
    {
        private readonly IUserManager _userManager;

        public UserAppService(IUserManager userManager)
        {
            _userManager = userManager;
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

            return await _userManager.UpdateUserAndRoleAsync(userRecord, model.Role);
        }

        public async Task<string[]?> Delete(int id)
        {
            return await _userManager.DeleteUserAsync(id);
        }
    }
}