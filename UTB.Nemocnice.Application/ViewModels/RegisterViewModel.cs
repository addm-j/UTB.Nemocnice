using System;
using System.ComponentModel.DataAnnotations;
using UTB.Nemocnice.Domain.Validations;

namespace UTB.Nemocnice.Application.ViewModels
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Uživatelské jméno je povinné.")]
        [StringLength(50)]
        public required string Username { get; set; }

        [Required(ErrorMessage = "Jméno je povinné.")]
        [StringLength(50)]
        [FirstLetterUppercase]
        [Display(Name = "Jméno")]
        public required string FirstName { get; set; }

        [Required(ErrorMessage = "Příjmení je povinné.")]
        [StringLength(50)]
        [FirstLetterUppercase]
        [Display(Name = "Příjmení")]
        public required string LastName { get; set; }

        [Required(ErrorMessage = "Datum narození je povinné.")]
        [DataType(DataType.Date)]
        [Display(Name = "Datum narození")]
        public DateTime BirthDate { get; set; } = new DateTime(1990, 1, 1);

        [Required(ErrorMessage = "Číslo pojištěnce je povinné.")]
        [StringLength(20, ErrorMessage = "Číslo pojištěnce může mít maximálně 20 znaků.")]
        [Display(Name = "Číslo pojištěnce")]
        public string InsuranceNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email je povinný.")]
        [EmailAddress(ErrorMessage = "Neplatný formát emailu.")]
        public required string Email { get; set; }

        [Required(ErrorMessage = "Heslo je povinné.")]
        [DataType(DataType.Password)]
        [StringLength(100, ErrorMessage = "{0} musí mít alespoň {2} a maximálně {1} znaků.", MinimumLength = 4)]
        public required string Password { get; set; }

        [Required(ErrorMessage = "Potvrzení hesla je povinné.")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Zadaná hesla se neshodují.")]
        [Display(Name = "Potvrzení hesla")]
        public required string RepeatedPassword { get; set; }
    }
}