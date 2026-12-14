using System;
using System.ComponentModel.DataAnnotations;
using UTB.Nemocnice.Domain.Entities.Enums;
using UTB.Nemocnice.Domain.Validations;

namespace UTB.Nemocnice.Application.ViewModels
{
    public class ProfileViewModel
    {
        public string UserName { get; set; } = string.Empty;
        public Roles Role { get; set; }

        [Required(ErrorMessage = "Jméno je povinné.")]
        [StringLength(50)]
        [FirstLetterUppercase]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Příjmení je povinné.")]
        [StringLength(50)]
        [FirstLetterUppercase]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "E-mail je povinný.")]
        [EmailAddress(ErrorMessage = "Neplatný formát e-mailu.")]
        public string Email { get; set; } = string.Empty;

        [Phone(ErrorMessage = "Neplatný formát telefonního čísla.")]
        public string? PhoneNumber { get; set; }

        // Karta lékaře (zobrazí se pro roli Doctor)
        public int? DoctorId { get; set; }

        [StringLength(100)]
        [FirstLetterUppercase]
        public string? Specialization { get; set; }

        public int? DepartmentId { get; set; }

        // Karta pacienta (zobrazí se pro roli Patient)
        public int? PatientId { get; set; }

        [DataType(DataType.Date)]
        public DateTime? BirthDate { get; set; }

        [StringLength(20)]
        public string? InsuranceNumber { get; set; }
    }
}