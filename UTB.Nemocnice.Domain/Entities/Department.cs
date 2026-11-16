using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using UTB.Nemocnice.Domain.Validations;
using System.Text;

namespace UTB.Nemocnice.Domain.Entities
{
    [Table(nameof(Department))]
    public class Department : Entity<int>
    {
        [Required]
        [StringLength(100)]
        [FirstLetterUppercase]
        public string Name { get; set; }

        [StringLength(500)]
        public string Description { get; set; }

        public virtual ICollection<Doctor> Doctors { get; set; }

        public Department()
        {
            Doctors = new HashSet<Doctor>();
        }
    }
}
