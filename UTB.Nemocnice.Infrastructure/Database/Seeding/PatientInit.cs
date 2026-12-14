using System;
using System.Collections.Generic;
using UTB.Nemocnice.Domain.Entities;

namespace UTB.Nemocnice.Infrastructure.Database.Seeding
{
    public class PatientInit
    {
        public IList<Patient> GetPatients()
        {
            IList<Patient> patients = new List<Patient>
            {
                new Patient
                {
                    Id = 1,
                    FirstName = "Karel",
                    LastName = "Vomáčka",
                    BirthDate = new DateTime(1980, 5, 15),
                    InsuranceNumber = "111222333",
                    UserId = 3
                },
                new Patient
                {
                    Id = 2,
                    FirstName = "Eva",
                    LastName = "Dvořáková",
                    BirthDate = new DateTime(1995, 10, 20),
                    InsuranceNumber = "444555666",
                    UserId = null
                }
            };
            return patients;
        }
    }
}