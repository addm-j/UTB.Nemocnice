using System.ComponentModel.DataAnnotations;

namespace UTB.Nemocnice.Domain.Entities.Enums
{
    public enum Roles
    {
        [Display(Name = "Administrátor")]
        Admin,

        [Display(Name = "Lékař")]
        Doctor,

        [Display(Name = "Zdravotní sestra")]
        Nurse,

        [Display(Name = "Pacient")]
        Patient
    }
}