using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace UTB.Nemocnice.Domain.Entities.Enums
{
    public enum AppointmentType
    {
        [Display(Name = "Vyšetření")]
        Vysetreni = 1,

        [Display(Name = "Očkování")]
        Ockovani = 2,

        [Display(Name = "Kontrola")]
        Kontrola = 3
    }

    public enum AppointmentStatus
    {
        [Display(Name = "Volno")]
        Volno = 1,

        [Display(Name = "Rezervováno")]
        Rezervovano = 2,

        [Display(Name = "Dokončeno")]
        Dokonceno = 3,

        [Display(Name = "Zrušeno")]
        Zruseno = 4
    }
}
