using System.Collections.Generic;
using UTB.Nemocnice.Domain.Entities;

namespace UTB.Nemocnice.Infrastructure.Database.Seeding
{
    public class DoctorInit
    {
        public IList<Doctor> GetDoctors()
        {
            IList<Doctor> doctors = new List<Doctor>
            {
                new Doctor
                {
                    Id = 1,
                    FirstName = "Jan",
                    LastName = "Novák",
                    Specialization = "Kardiolog",
                    DepartmentId = 1,
                    UserId = 2
                },
                new Doctor
                {
                    Id = 2,
                    FirstName = "Petr",
                    LastName = "Svoboda",
                    Specialization = "Chirurg",
                    DepartmentId = 2,
                    UserId = null
                },
                new Doctor
                {
                    Id = 3,
                    FirstName = "Jana",
                    LastName = "Nová",
                    Specialization = "Pediatr",
                    DepartmentId = 3,
                    UserId = null
                }
            };
            return doctors;
        }
    }
}