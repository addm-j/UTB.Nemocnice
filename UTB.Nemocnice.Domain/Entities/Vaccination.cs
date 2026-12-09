using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UTB.Nemocnice.Domain.Entities
{
    [Table(nameof(Vaccination))]
    public class Vaccination : Entity<int>
    {
        [Required(ErrorMessage = "Vyberte pacienta.")]
        public int PatientId { get; set; }
        [ForeignKey(nameof(PatientId))]
        public virtual Patient? Patient { get; set; }

        [Required(ErrorMessage = "Název vakcíny je povinný.")]
        [StringLength(100, ErrorMessage = "Název vakcíny může mít maximálně 100 znaků.")]
        public string VaccineName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Datum podání vakcíny je povinné.")]
        [DataType(DataType.Date)]
        public DateTime DateGiven { get; set; }

        [DataType(DataType.Date)]
        public DateTime? NextDoseDate { get; set; }
    }
}