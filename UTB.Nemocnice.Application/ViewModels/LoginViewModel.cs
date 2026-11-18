using System.ComponentModel.DataAnnotations;

namespace UTB.Nemocnice.Application.ViewModels
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Uživatelské jméno je povinné.")]
        public required string Username { get; set; }

        [Required(ErrorMessage = "Heslo je povinné.")]
        [DataType(DataType.Password)]
        public required string Password { get; set; }

        [Display(Name = "Pamatovat si mě")]
        public bool RememberMe { get; set; }

        public string? LoginFailed { get; set; }
    }
}