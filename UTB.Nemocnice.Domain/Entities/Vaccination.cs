using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace UTB.Nemocnice.Domain.Entities
{
    [Table(nameof(Vaccination))]
    public class Vaccination : Entity<int>
    {
        [Required]
        public int PatientId { get; set; }
        [ForeignKey(nameof(PatientId))]
        public virtual Patient Patient { get; set; }

        [Required]
        [StringLength(100)]
        public string VaccineName { get; set; }

        [Required]
        public DateTime DateGiven { get; set; }

        public DateTime? NextDoseDate { get; set; }
    }
}
