using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using UTB.Nemocnice.Domain.Validations;

namespace UTB.Nemocnice.Domain.Entities
{
    [Table(nameof(Doctor))]
    public class Doctor : Entity<int>
    {
        [Required(ErrorMessage = "Jméno je povinné.")]
        [StringLength(50)]
        [FirstLetterUppercase]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Příjmení je povinné.")]
        [StringLength(50)]
        [FirstLetterUppercase]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Specializace je povinná.")]
        [StringLength(100)]
        [FirstLetterUppercase]
        public string Specialization { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vyberte oddělení.")]
        public int DepartmentId { get; set; }

        [ForeignKey(nameof(DepartmentId))]
        public virtual Department? Department { get; set; }

        public int? UserId { get; set; }


        public virtual ICollection<Appointment> Appointments { get; set; }
        public virtual ICollection<MedicalRecord> MedicalRecords { get; set; }

        public Doctor()
        {
            Appointments = new HashSet<Appointment>();
            MedicalRecords = new HashSet<MedicalRecord>();
        }
    }
}