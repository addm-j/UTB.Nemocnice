using System;
using System.ComponentModel.DataAnnotations;
using UTB.Nemocnice.Domain.Entities.Enums;
using UTB.Nemocnice.Domain.Validations;

namespace UTB.Nemocnice.Application.ViewModels
{
    public class CreateUserViewModel
    {
        [Required(ErrorMessage = "Uživatelské jméno je povinné.")]
        [StringLength(50)]
        public string UserName { get; set; } = string.Empty;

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

        [Required(ErrorMessage = "Heslo je povinné.")]
        [DataType(DataType.Password)]
        [StringLength(100, ErrorMessage = "{0} musí mít alespoň {2} a maximálně {1} znaků.", MinimumLength = 4)]
        [Display(Name = "Heslo")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Potvrzení hesla je povinné.")]
        [DataType(DataType.Password)]
        [Compare(nameof(Password), ErrorMessage = "Zadaná hesla se neshodují.")]
        public string RepeatedPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vyberte roli uživatele.")]
        public Roles Role { get; set; } = Roles.Doctor;

        [StringLength(100)]
        [FirstLetterUppercase]
        public string? Specialization { get; set; }

        public int? DepartmentId { get; set; }

        [DataType(DataType.Date)]
        public DateTime? BirthDate { get; set; }

        [StringLength(20, ErrorMessage = "Číslo pojištěnce může mít maximálně 20 znaků.")]
        public string? InsuranceNumber { get; set; }
    }
}