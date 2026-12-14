using Microsoft.AspNetCore.Identity;
using UTB.Nemocnice.Domain.Entities.Enums;
using UTB.Nemocnice.Domain.Entities.Interfaces;
using UTB.Nemocnice.Domain.Entities.Interfaces.Managers;
using UTB.Nemocnice.Domain.Interfaces;
using UTB.Nemocnice.Infrastructure.Identity;

namespace UTB.Nemocnice.Infrastructure.Managers
{
    public class AccountIdentityManager : IAccountManager
    {
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;

        public AccountIdentityManager(UserManager<User> userManager, SignInManager<User> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        public async Task<bool> Login(string username, string password, bool rememberMe)
        {
            var result = await _signInManager.PasswordSignInAsync(username, password, rememberMe, lockoutOnFailure: false);
            return result.Succeeded;
        }

        public async Task Logout()
        {
            await _signInManager.SignOutAsync();
        }

        public async Task<string[]?> Register(IUser user, string password, Roles role)
        {
            User identityUser = new User
            {
                UserName = user.UserName,
                Email = user.Email,
                FirstName = user.FirstName ?? string.Empty,
                LastName = user.LastName ?? string.Empty
            };

            IdentityResult result = await _userManager.CreateAsync(identityUser, password);

            if (result.Succeeded)
            {
                user.Id = identityUser.Id;

                IdentityResult roleResult = await _userManager.AddToRoleAsync(identityUser, role.ToString());
                if (!roleResult.Succeeded)
                {
                    return roleResult.Errors.Select(e => e.Description).ToArray();
                }

                return null;
            }

            return result.Errors.Select(e => e.Description).ToArray();
        }
    }
}