using System;
using System.Collections.Generic;
using UTB.Nemocnice.Domain.Entities;

namespace UTB.Nemocnice.Application.ViewModels
{
    public class DoctorsViewModel
    {
        public int? SelectedDepartmentId { get; set; }
        public string? SearchQuery { get; set; }
        public bool OnlyWithAvailableSlots { get; set; }

        public IList<Doctor> Doctors { get; set; } = new List<Doctor>();
        public Dictionary<int, int> AvailableSlotsByDoctor { get; set; } = new Dictionary<int, int>();
        public Dictionary<int, DateTime> NextAvailableDateByDoctor { get; set; } = new Dictionary<int, DateTime>();
    }
}