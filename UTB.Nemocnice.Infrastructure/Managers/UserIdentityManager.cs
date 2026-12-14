using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using UTB.Nemocnice.Domain.Entities.Enums;
using UTB.Nemocnice.Domain.Interfaces;
using UTB.Nemocnice.Domain.Interfaces.Managers;
using UTB.Nemocnice.Infrastructure.Identity;

namespace UTB.Nemocnice.Infrastructure.Managers
{
    public class UserIdentityManager : IUserManager
    {
        private readonly UserManager<User> _userManager;

        public UserIdentityManager(UserManager<User> userManager)
        {
            _userManager = userManager;
        }

        public async Task<IList<(IUser User, Roles Role)>> GetAllWithRolesAsync()
        {
            var users = await _userManager.Users
                .OrderBy(u => u.Id)
                .ToListAsync();

            var result = new List<(IUser User, Roles Role)>();

            foreach (var user in users)
            {
                var roleNames = await _userManager.GetRolesAsync(user);
                Roles role = ParseRole(roleNames.FirstOrDefault());
                result.Add((user, role));
            }

            return result;
        }

        public async Task<(IUser User, Roles Role)?> GetByIdWithRoleAsync(int id)
        {
            var user = await _userManager.FindByIdAsync(id.ToString());
            if (user == null)
            {
                return null;
            }

            var roleNames = await _userManager.GetRolesAsync(user);
            Roles role = ParseRole(roleNames.FirstOrDefault());

            return (user, role);
        }

        public async Task<string[]?> UpdateUserAndRoleAsync(IUser updatedUser, Roles newRole)
        {
            var user = await _userManager.FindByIdAsync(updatedUser.Id.ToString());
            if (user == null)
            {
                return new[] { "Uživatel nebyl nalezen." };
            }

            user.UserName = updatedUser.UserName;
            user.FirstName = updatedUser.FirstName ?? string.Empty;
            user.LastName = updatedUser.LastName ?? string.Empty;
            user.Email = updatedUser.Email;
            user.PhoneNumber = updatedUser.PhoneNumber;

            var updateResult = await _userManager.UpdateAsync(user);
            if (!updateResult.Succeeded)
            {
                return updateResult.Errors.Select(e => e.Description).ToArray();
            }

            var currentRoles = await _userManager.GetRolesAsync(user);
            string targetRoleName = newRole.ToString();

            if (!currentRoles.Contains(targetRoleName) || currentRoles.Count != 1)
            {
                if (currentRoles.Count > 0)
                {
                    var removeResult = await _userManager.RemoveFromRolesAsync(user, currentRoles);
                    if (!removeResult.Succeeded)
                    {
                        return removeResult.Errors.Select(e => e.Description).ToArray();
                    }
                }

                var addResult = await _userManager.AddToRoleAsync(user, targetRoleName);
                if (!addResult.Succeeded)
                {
                    return addResult.Errors.Select(e => e.Description).ToArray();
                }
            }

            return null;
        }

        public async Task<string[]?> DeleteUserAsync(int id)
        {
            var user = await _userManager.FindByIdAsync(id.ToString());
            if (user == null)
            {
                return new[] { "Uživatel nebyl nalezen." };
            }

            var result = await _userManager.DeleteAsync(user);
            return result.Succeeded
                ? null
                : result.Errors.Select(e => e.Description).ToArray();
        }

        private static Roles ParseRole(string? roleName)
        {
            if (!string.IsNullOrWhiteSpace(roleName) && Enum.TryParse<Roles>(roleName, out var parsedRole))
            {
                return parsedRole;
            }
            return Roles.Patient;
        }

        public async Task<string[]?> UpdateProfileAsync(IUser updatedUser)
        {
            var user = await _userManager.FindByIdAsync(updatedUser.Id.ToString());
            if (user == null)
            {
                return new[] { "Uživatel nebyl nalezen." };
            }

            user.FirstName = updatedUser.FirstName ?? string.Empty;
            user.LastName = updatedUser.LastName ?? string.Empty;
            user.Email = updatedUser.Email;
            user.PhoneNumber = updatedUser.PhoneNumber;

            var result = await _userManager.UpdateAsync(user);
            return result.Succeeded
                ? null
                : result.Errors.Select(e => e.Description).ToArray();
        }

        public async Task<string[]?> UpdateUserNameFieldsAsync(int userId, string firstName, string lastName)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user == null)
            {
                return null;
            }

            user.FirstName = firstName;
            user.LastName = lastName;

            var result = await _userManager.UpdateAsync(user);
            return result.Succeeded
                ? null
                : result.Errors.Select(e => e.Description).ToArray();
        }

        public async Task<string[]?> CreateUserWithRoleAsync(IUser newUser, string password, Roles role)
        {
            User identityUser = new User
            {
                UserName = newUser.UserName,
                Email = newUser.Email,
                FirstName = newUser.FirstName ?? string.Empty,
                LastName = newUser.LastName ?? string.Empty,
                PhoneNumber = newUser.PhoneNumber
            };

            IdentityResult createResult = await _userManager.CreateAsync(identityUser, password);
            if (!createResult.Succeeded)
            {
                return createResult.Errors.Select(e => e.Description).ToArray();
            }

            newUser.Id = identityUser.Id;

            IdentityResult roleResult = await _userManager.AddToRoleAsync(identityUser, role.ToString());
            if (!roleResult.Succeeded)
            {
                await _userManager.DeleteAsync(identityUser);
                return roleResult.Errors.Select(e => e.Description).ToArray();
            }

            return null;
        }
    }
}