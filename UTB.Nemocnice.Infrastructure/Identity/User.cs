using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using UTB.Nemocnice.Domain.Interfaces;

namespace UTB.Nemocnice.Infrastructure.Identity
{
    public class User : IdentityUser<int>, IEntity<int>, IUser
    {
        [Required]
        public virtual string? FirstName { get; set; } = string.Empty;

        [Required]
        public virtual string? LastName { get; set; } = string.Empty;
    }
}