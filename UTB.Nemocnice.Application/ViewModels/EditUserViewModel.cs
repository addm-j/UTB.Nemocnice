using System.ComponentModel.DataAnnotations;
using UTB.Nemocnice.Domain.Entities.Enums;
using UTB.Nemocnice.Domain.Validations;

namespace UTB.Nemocnice.Application.ViewModels
{
    public class EditUserViewModel
    {
        public int Id { get; set; }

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

        [Required(ErrorMessage = "Email je povinný.")]
        [EmailAddress(ErrorMessage = "Neplatný formát emailu.")]
        public string Email { get; set; } = string.Empty;

        [Phone(ErrorMessage = "Neplatný formát telefonního čísla.")]
        public string? PhoneNumber { get; set; }

        [Required(ErrorMessage = "Vyberte roli uživatele.")]
        public Roles Role { get; set; }
    }
}