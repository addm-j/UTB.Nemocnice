using System.Collections.Generic;
using UTB.Nemocnice.Domain.Entities;
using UTB.Nemocnice.Domain.Entities.Enums;

namespace UTB.Nemocnice.Application.ViewModels
{
    public class ReservationViewModel
    {
        public int? SelectedDepartmentId { get; set; }
        public int? SelectedDoctorId { get; set; }
        public AppointmentType? SelectedType { get; set; }

        public IList<Appointment> AvailableAppointments { get; set; } = new List<Appointment>();
        public IList<Appointment> MyAppointments { get; set; } = new List<Appointment>();
    }
}