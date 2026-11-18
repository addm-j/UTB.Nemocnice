using Microsoft.AspNetCore.Identity;
using System.Collections.Generic;
using UTB.Nemocnice.Infrastructure.Identity;
using UTB.Nemocnice.Domain.Entities.Enums;

namespace UTB.Nemocnice.Infrastructure.Database.Seeding
{
    public class RoleInit
    {
        public IList<Role> GetRoles()
        {
            IList<Role> roles = new List<Role>
            {
                new Role
                {
                    Id = 1,
                    Name = Roles.Admin.ToString(),
                    NormalizedName = Roles.Admin.ToString().ToUpper(),
                    ConcurrencyStamp = "1"
                },
                new Role
                {
                    Id = 2,
                    Name = Roles.Doctor.ToString(),
                    NormalizedName = Roles.Doctor.ToString().ToUpper(),
                    ConcurrencyStamp = "2"
                },
                new Role
                {
                    Id = 3,
                    Name = Roles.Nurse.ToString(),
                    NormalizedName = Roles.Nurse.ToString().ToUpper(),
                    ConcurrencyStamp = "3"
                },
                new Role
                {
                    Id = 4,
                    Name = Roles.Patient.ToString(),
                    NormalizedName = Roles.Patient.ToString().ToUpper(),
                    ConcurrencyStamp = "4"
                }
            };
            return roles;
        }
    }
}