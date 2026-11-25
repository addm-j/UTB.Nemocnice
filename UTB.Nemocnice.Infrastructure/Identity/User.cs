using Microsoft.AspNetCore.Identity;
using UTB.Nemocnice.Domain.Entities.Interfaces;
using UTB.Nemocnice.Domain.Interfaces;

namespace UTB.Nemocnice.Infrastructure.Identity
{
    public class User : IdentityUser<int>, IEntity<int>, IUser
    {
        public virtual string FirstName { get; set; } = string.Empty;
        public virtual string LastName { get; set; } = string.Empty;
    }
}