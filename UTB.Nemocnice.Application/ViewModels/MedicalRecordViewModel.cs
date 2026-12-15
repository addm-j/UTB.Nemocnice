using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using UTB.Nemocnice.Domain.Interfaces;

namespace UTB.Nemocnice.Application.ViewModels
{
    public class MedicalRecordViewModel : IValidatableObject
    {
        private static readonly string[] AllowedExtensions = { ".pdf", ".jpg", ".jpeg", ".png", ".doc", ".docx" };
        private const long MaxAttachmentSizeBytes = 10 * 1024 * 1024; // 10 MB

        public int Id { get; set; }

        [Required(ErrorMessage = "Vyberte pacienta.")]
        public int PatientId { get; set; }

        [Required(ErrorMessage = "Vyberte lékaře.")]
        public int DoctorId { get; set; }

        public int? AppointmentId { get; set; }

        [Required(ErrorMessage = "Datum záznamu je povinné.")]
        public DateTime Date { get; set; }

        [Required(ErrorMessage = "Diagnóza je povinná.")]
        public string Diagnosis { get; set; } = string.Empty;

        [DisplayFormat(ConvertEmptyStringToNull = false)]
        public string? Prescription { get; set; } = string.Empty;

        [DisplayFormat(ConvertEmptyStringToNull = false)]
        public string? Notes { get; set; } = string.Empty;

        public IFile? Attachment { get; set; }

        public string? AttachmentPath { get; set; }

        public string? AttachmentFileName { get; set; }

        public bool RemoveAttachment { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (Attachment != null && Attachment.Length > 0)
            {
                if (Attachment.Length > MaxAttachmentSizeBytes)
                {
                    yield return new ValidationResult(
                        "Maximální velikost přílohy je 10 MB.",
                        new[] { nameof(Attachment) });
                }

                string extension = Path.GetExtension(Attachment.FileName).ToLowerInvariant();
                if (!AllowedExtensions.Contains(extension))
                {
                    yield return new ValidationResult(
                        "Povolené formáty přílohy jsou: PDF, JPG, PNG, DOC, DOCX.",
                        new[] { nameof(Attachment) });
                }
            }
        }
    }
}