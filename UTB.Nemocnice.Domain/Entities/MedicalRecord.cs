using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UTB.Nemocnice.Domain.Entities
{
    [Table(nameof(MedicalRecord))]
    public class MedicalRecord : Entity<int>
    {
        [Required(ErrorMessage = "Vyberte pacienta.")]
        public int PatientId { get; set; }
        [ForeignKey(nameof(PatientId))]
        public virtual Patient? Patient { get; set; }

        [Required(ErrorMessage = "Vyberte lékaře.")]
        public int DoctorId { get; set; }
        [ForeignKey(nameof(DoctorId))]
        public virtual Doctor? Doctor { get; set; }

        public int? AppointmentId { get; set; }
        [ForeignKey(nameof(AppointmentId))]
        public virtual Appointment? Appointment { get; set; }

        [Required(ErrorMessage = "Datum záznamu je povinné.")]
        public DateTime Date { get; set; }

        [Required(ErrorMessage = "Diagnóza je povinná.")]
        public string Diagnosis { get; set; } = string.Empty;

        [DisplayFormat(ConvertEmptyStringToNull = false)]
        public string? Prescription { get; set; } = string.Empty;

        [DisplayFormat(ConvertEmptyStringToNull = false)]
        public string? Notes { get; set; } = string.Empty;

        public string? AttachmentPath { get; set; }
        public string? AttachmentFileName { get; set; }
    }
}