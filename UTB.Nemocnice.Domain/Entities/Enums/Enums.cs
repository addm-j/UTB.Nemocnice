using System;
using System.Collections.Generic;
using System.Text;

namespace UTB.Nemocnice.Domain.Entities.Enums
{
    public enum AppointmentType
    {
        Vysetreni = 1,
        Ockovani = 2,
        Kontrola = 3
    }

    public enum AppointmentStatus
    {
        Volno = 1,
        Rezervovano = 2,
        Dokonceno = 3,
        Zruseno = 4
    }
}
