using Microsoft.AspNetCore.Identity;
using UTB.Nemocnice.Domain.Interfaces;

namespace UTB.Nemocnice.Infrastructure.Identity
{
    public class Role : IdentityRole<int>, IEntity<int>
    {
        public Role() : base()
        {
        }

        public Role(string roleName) : base(roleName)
        {
        }
    }
}