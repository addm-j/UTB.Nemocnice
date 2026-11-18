using System;
using Microsoft.AspNetCore.Identity;
using UTB.Nemocnice.Domain.Interfaces;

namespace UTB.Nemocnice.Infrastructure.Identity
{
    public class User : IdentityUser<int>, IEntity<int>
    {
        public virtual string FirstName { get; set; }
        public virtual string LastName { get; set; }
    }
}