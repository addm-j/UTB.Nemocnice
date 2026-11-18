using Microsoft.AspNetCore.Identity;
using System.Collections.Generic;
using UTB.Nemocnice.Infrastructure.Identity;

namespace UTB.Nemocnice.Infrastructure.Database.Seeding
{
    public class UserInit
    {
        public IList<User> GetUsers()
        {
            IList<User> users = new List<User>
            {
                new User
                {
                    Id = 1,
                    FirstName = "Hlavní",
                    LastName = "Administrátor",
                    UserName = "admin",
                    NormalizedUserName = "ADMIN",
                    Email = "admin@nemocnice.cz",
                    NormalizedEmail = "ADMIN@NEMOCNICE.CZ",
                    EmailConfirmed = true,
                    PasswordHash = CreatePasswordHash("admin123"), // Defaultni heslo
                    SecurityStamp = "admin_security_stamp",
                    ConcurrencyStamp = "admin_concurrency_stamp"
                },
                new User
                {
                    Id = 2,
                    FirstName = "Jan",
                    LastName = "Novák",
                    UserName = "doctor",
                    NormalizedUserName = "DOCTOR",
                    Email = "novak@nemocnice.cz",
                    NormalizedEmail = "NOVAK@NEMOCNICE.CZ",
                    EmailConfirmed = true,
                    PasswordHash = CreatePasswordHash("doctor123"),
                    SecurityStamp = "doctor_security_stamp",
                    ConcurrencyStamp = "doctor_concurrency_stamp"
                },
                new User
                {
                    Id = 3,
                    FirstName = "Karel",
                    LastName = "Vomáčka",
                    UserName = "patient",
                    NormalizedUserName = "PATIENT",
                    Email = "karel@seznam.cz",
                    NormalizedEmail = "KAREL@SEZNAM.CZ",
                    EmailConfirmed = true,
                    PasswordHash = CreatePasswordHash("patient123"),
                    SecurityStamp = "patient_security_stamp",
                    ConcurrencyStamp = "patient_concurrency_stamp"
                }
            };
            return users;
        }

        private string CreatePasswordHash(string password)
        {
            PasswordHasher<User> passwordHasher = new PasswordHasher<User>();
            return passwordHasher.HashPassword(null!, password);
        }
    }
}
