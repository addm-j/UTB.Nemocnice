using System.Collections.Generic;
using UTB.Nemocnice.Domain.Entities;

namespace UTB.Nemocnice.Application.ViewModels
{
    public class PatientCardViewModel
    {
        public Patient Patient { get; set; } = null!;
        public IList<MedicalRecord> MedicalRecords { get; set; } = new List<MedicalRecord>();
        public IList<Vaccination> Vaccinations { get; set; } = new List<Vaccination>();
    }
}