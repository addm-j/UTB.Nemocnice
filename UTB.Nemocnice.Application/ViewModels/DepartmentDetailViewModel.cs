using System.Collections.Generic;
using UTB.Nemocnice.Domain.Entities;

namespace UTB.Nemocnice.Application.ViewModels
{
    public class DepartmentDetailViewModel
    {
        public Department Department { get; set; } = null!;
        public IList<Doctor> Doctors { get; set; } = new List<Doctor>();
        public IList<Appointment> AvailableAppointments { get; set; } = new List<Appointment>();
    }
}