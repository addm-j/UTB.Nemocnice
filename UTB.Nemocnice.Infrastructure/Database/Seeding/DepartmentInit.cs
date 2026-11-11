using System.Collections.Generic;
using UTB.Nemocnice.Domain.Entities;

namespace UTB.Nemocnice.Infrastructure.Database.Seeding
{
    public class DepartmentInit
    {
        public IList<Department> GetDepartments()
        {
            IList<Department> departments = new List<Department>
            {
                new Department
                {
                    Id = 1,
                    Name = "Kardiologie",
                    Description = "Oddělení pro léčbu onemocnění srdce a cév."
                },
                new Department
                {
                    Id = 2,
                    Name = "Chirurgie",
                    Description = "Oddělení operativní léčby."
                },
                new Department
                {
                    Id = 3,
                    Name = "Pediatrie",
                    Description = "Dětské oddělení."
                }
            };
            return departments;
        }
    }
}
