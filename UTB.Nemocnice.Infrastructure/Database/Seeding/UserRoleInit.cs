using Microsoft.AspNetCore.Identity;
using System.Collections.Generic;

namespace UTB.Nemocnice.Infrastructure.Database.Seeding
{
    public class UserRoleInit
    {
        public IList<IdentityUserRole<int>> GetUserRoles()
        {
            IList<IdentityUserRole<int>> userRoles = new List<IdentityUserRole<int>>
            {
                new IdentityUserRole<int>
                {
                    UserId = 1, // Admin user
                    RoleId = 1  // Admin role
                },
                new IdentityUserRole<int>
                {
                    UserId = 2, // Doctor user
                    RoleId = 2  // Doctor role
                },
                new IdentityUserRole<int>
                {
                    UserId = 3, // Patient user
                    RoleId = 4  // Patient role
                }
            };
            return userRoles;
        }
    }
}
