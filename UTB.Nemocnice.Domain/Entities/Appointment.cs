using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using UTB.Nemocnice.Domain.Entities.Enums;

namespace UTB.Nemocnice.Domain.Entities
{
    [Table(nameof(Appointment))]
    public class Appointment : Entity<int>
    {
        [Required]
        public DateTime DateTime { get; set; }

        public int? PatientId { get; set; }
        [ForeignKey(nameof(PatientId))]
        public virtual Patient Patient { get; set; }

        [Required]
        public int DoctorId { get; set; }
        [ForeignKey(nameof(DoctorId))]
        public virtual Doctor Doctor { get; set; }

        [Required]
        public AppointmentType Type { get; set; }

        [Required]
        public AppointmentStatus Status { get; set; }
    }
}
