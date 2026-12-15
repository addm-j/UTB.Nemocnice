using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UTB.Nemocnice.Application.Abstraction;
using UTB.Nemocnice.Application.ViewModels;
using UTB.Nemocnice.Domain.Entities;
using UTB.Nemocnice.Domain.Interfaces.Repository;

namespace UTB.Nemocnice.Application.Implementation
{
    public class HomeService : IHomeService
    {
        private readonly IDepartmentAppService _departmentAppService;
        private readonly IDoctorAppService _doctorAppService;
        private readonly IDepartmentRepository _departmentRepository;
        private readonly IAppointmentAppService _appointmentAppService;

        public HomeService(
            IDepartmentAppService departmentAppService,
            IDoctorAppService doctorAppService,
            IDepartmentRepository departmentRepository,
            IAppointmentAppService appointmentAppService)
        {
            _departmentAppService = departmentAppService;
            _doctorAppService = doctorAppService;
            _departmentRepository = departmentRepository;
            _appointmentAppService = appointmentAppService;
        }

        public async Task<IndexViewModel> GetHomeIndexViewModel()
        {
            var departments = (await _departmentAppService.SelectAll()).ToList();
            var allDoctors = (await _doctorAppService.SelectAll()).ToList();
            var availableAppointments = (await _appointmentAppService.SelectAvailable()).ToList();

            var slotsByDoctor = availableAppointments
                .GroupBy(a => a.DoctorId)
                .ToDictionary(g => g.Key, g => g.Count());

            var nextDateByDoctor = availableAppointments
                .GroupBy(a => a.DoctorId)
                .ToDictionary(g => g.Key, g => g.Min(a => a.DateTime));

            // Prioritně až 4 lékaři s nejbližším volným termínem
            var doctorLookup = allDoctors.ToDictionary(d => d.Id);
            var featuredDoctors = new List<Doctor>();

            foreach (var doctorId in nextDateByDoctor.OrderBy(x => x.Value).Select(x => x.Key))
            {
                if (doctorLookup.TryGetValue(doctorId, out var doc))
                {
                    featuredDoctors.Add(doc);
                    if (featuredDoctors.Count == 4)
                    {
                        break;
                    }
                }
            }

            // Doplnění do 4 karet prvními lékaři z tabulky, pokud je volných termínů méně
            if (featuredDoctors.Count < 4)
            {
                var selectedIds = featuredDoctors.Select(d => d.Id).ToHashSet();
                var fallbackDoctors = allDoctors
                    .Where(d => !selectedIds.Contains(d.Id))
                    .Take(4 - featuredDoctors.Count);

                featuredDoctors.AddRange(fallbackDoctors);
            }

            return new IndexViewModel
            {
                Departments = departments,
                Doctors = featuredDoctors,
                TotalDepartmentsCount = departments.Count,
                TotalDoctorsCount = allDoctors.Count,
                AvailableAppointmentsCount = availableAppointments.Count,
                AvailableSlotsByDoctor = slotsByDoctor,
                NextAvailableDateByDoctor = nextDateByDoctor
            };
        }

        public async Task<DepartmentDetailViewModel?> GetDepartmentDetailViewModel(int departmentId)
        {
            var department = await _departmentRepository.GetByIdWithDoctorsAsync(departmentId);
            if (department == null)
            {
                return null;
            }

            var availableAppointments = await _appointmentAppService.SelectAvailable(departmentId: departmentId);

            return new DepartmentDetailViewModel
            {
                Department = department,
                Doctors = department.Doctors
                    .OrderBy(d => d.LastName)
                    .ThenBy(d => d.FirstName)
                    .ToList(),
                AvailableAppointments = availableAppointments.ToList()
            };
        }

        public async Task<DoctorsViewModel> GetDoctorsViewModel(
            int? departmentId = null,
            string? searchQuery = null,
            bool onlyWithAvailableSlots = false)
        {
            var doctors = await _doctorAppService.SelectAll();
            var availableAppointments = (await _appointmentAppService.SelectAvailable()).ToList();

            var slotsByDoctor = availableAppointments
                .GroupBy(a => a.DoctorId)
                .ToDictionary(g => g.Key, g => g.Count());

            var nextDateByDoctor = availableAppointments
                .GroupBy(a => a.DoctorId)
                .ToDictionary(g => g.Key, g => g.Min(a => a.DateTime));

            if (departmentId.HasValue)
            {
                doctors = doctors.Where(d => d.DepartmentId == departmentId.Value);
            }

            if (!string.IsNullOrWhiteSpace(searchQuery))
            {
                string term = searchQuery.Trim();
                doctors = doctors.Where(d =>
                    d.FirstName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    d.LastName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    d.Specialization.Contains(term, StringComparison.OrdinalIgnoreCase));
            }

            if (onlyWithAvailableSlots)
            {
                doctors = doctors.Where(d => slotsByDoctor.ContainsKey(d.Id));
            }

            return new DoctorsViewModel
            {
                SelectedDepartmentId = departmentId,
                SearchQuery = searchQuery,
                OnlyWithAvailableSlots = onlyWithAvailableSlots,
                Doctors = doctors
                    .OrderBy(d => d.LastName)
                    .ThenBy(d => d.FirstName)
                    .ToList(),
                AvailableSlotsByDoctor = slotsByDoctor,
                NextAvailableDateByDoctor = nextDateByDoctor
            };
        }
    }
}