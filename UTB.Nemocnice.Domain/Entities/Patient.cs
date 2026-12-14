using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using UTB.Nemocnice.Domain.Validations;

namespace UTB.Nemocnice.Domain.Entities
{
    [Table(nameof(Patient))]
    public class Patient : Entity<int>
    {
        [Required(ErrorMessage = "Jméno je povinné.")]
        [StringLength(50)]
        [FirstLetterUppercase]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Příjmení je povinné.")]
        [StringLength(50)]
        [FirstLetterUppercase]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Datum narození je povinné.")]
        [DataType(DataType.Date)]
        public DateTime BirthDate { get; set; }

        [Required(ErrorMessage = "Číslo pojištěnce je povinné.")]
        [StringLength(20)]
        public string InsuranceNumber { get; set; } = string.Empty;

        public int? UserId { get; set; }

        public virtual ICollection<Appointment> Appointments { get; set; }
        public virtual ICollection<MedicalRecord> MedicalRecords { get; set; }
        public virtual ICollection<Vaccination> Vaccinations { get; set; }

        public Patient()
        {
            Appointments = new HashSet<Appointment>();
            MedicalRecords = new HashSet<MedicalRecord>();
            Vaccinations = new HashSet<Vaccination>();
        }
    }
}