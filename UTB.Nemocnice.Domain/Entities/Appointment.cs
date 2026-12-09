using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using UTB.Nemocnice.Domain.Entities.Enums;

namespace UTB.Nemocnice.Domain.Entities
{
    [Table(nameof(Appointment))]
    public class Appointment : Entity<int>
    {
        [Required(ErrorMessage = "Datum a čas termínu jsou povinné.")]
        public DateTime DateTime { get; set; }

        public int? PatientId { get; set; }
        [ForeignKey(nameof(PatientId))]
        public virtual Patient? Patient { get; set; }

        [Required(ErrorMessage = "Vyberte lékaře.")]
        public int DoctorId { get; set; }
        [ForeignKey(nameof(DoctorId))]
        public virtual Doctor? Doctor { get; set; }

        [Required(ErrorMessage = "Vyberte typ termínu.")]
        public AppointmentType Type { get; set; }

        [Required(ErrorMessage = "Vyberte stav termínu.")]
        public AppointmentStatus Status { get; set; }
    }
}