using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using UTB.Nemocnice.Domain.Validations;

namespace UTB.Nemocnice.Domain.Entities
{
    [Table(nameof(Department))]
    public class Department : Entity<int>
    {
        [Required]
        [StringLength(100)]
        [FirstLetterUppercase]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        public virtual ICollection<Doctor> Doctors { get; set; }

        public Department()
        {
            Doctors = new HashSet<Doctor>();
        }
    }
}