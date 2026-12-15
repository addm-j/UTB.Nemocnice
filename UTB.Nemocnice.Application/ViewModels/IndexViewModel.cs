using System;
using System.Collections.Generic;
using UTB.Nemocnice.Domain.Entities;

namespace UTB.Nemocnice.Application.ViewModels
{
    public class IndexViewModel
    {
        public IList<Department> Departments { get; set; } = new List<Department>();
        public IList<Doctor> Doctors { get; set; } = new List<Doctor>();

        public int TotalDepartmentsCount { get; set; }
        public int TotalDoctorsCount { get; set; }
        public int AvailableAppointmentsCount { get; set; }

        public Dictionary<int, int> AvailableSlotsByDoctor { get; set; } = new Dictionary<int, int>();
        public Dictionary<int, DateTime> NextAvailableDateByDoctor { get; set; } = new Dictionary<int, DateTime>();
    }
}