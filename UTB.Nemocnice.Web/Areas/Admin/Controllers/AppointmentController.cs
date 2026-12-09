using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using UTB.Nemocnice.Application.Abstraction;
using UTB.Nemocnice.Domain.Entities;
using UTB.Nemocnice.Domain.Entities.Enums;

namespace UTB.Nemocnice.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = $"{nameof(Roles.Admin)}, {nameof(Roles.Doctor)}, {nameof(Roles.Nurse)}")]
    public class AppointmentController : Controller
    {
        private readonly IAppointmentAppService _appointmentAppService;
        private readonly IDoctorAppService _doctorAppService;
        private readonly IPatientAppService _patientAppService;

        public AppointmentController(
            IAppointmentAppService appointmentAppService,
            IDoctorAppService doctorAppService,
            IPatientAppService patientAppService)
        {
            _appointmentAppService = appointmentAppService;
            _doctorAppService = doctorAppService;
            _patientAppService = patientAppService;
        }

        [HttpGet]
        public async Task<IActionResult> Select()
        {
            var appointments = (await _appointmentAppService.SelectAll()).ToList();
            return View(appointments);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await SetSelectLists();
            var model = new Appointment
            {
                DateTime = DateTime.Today.AddDays(1).AddHours(8),
                Status = AppointmentStatus.Volno
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Appointment appointment)
        {
            if (ModelState.IsValid)
            {
                await _appointmentAppService.Create(appointment);
                return RedirectToAction(nameof(Select));
            }

            await SetSelectLists(appointment.DoctorId, appointment.PatientId);
            return View(appointment);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var appointment = await _appointmentAppService.SelectById(id);
            if (appointment == null)
            {
                return NotFound();
            }

            await SetSelectLists(appointment.DoctorId, appointment.PatientId);
            return View(appointment);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Appointment appointment)
        {
            if (ModelState.IsValid)
            {
                bool edited = await _appointmentAppService.Edit(appointment);
                if (!edited)
                {
                    return NotFound();
                }
                return RedirectToAction(nameof(Select));
            }

            await SetSelectLists(appointment.DoctorId, appointment.PatientId);
            return View(appointment);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            await _appointmentAppService.Delete(id);
            return RedirectToAction(nameof(Select));
        }

        private async Task SetSelectLists(int? selectedDoctorId = null, int? selectedPatientId = null)
        {
            var doctors = (await _doctorAppService.SelectAll())
                .Select(d => new
                {
                    d.Id,
                    FullName = $"MUDr. {d.FirstName} {d.LastName} ({d.Specialization})"
                });

            var patients = (await _patientAppService.SelectAll())
                .Select(p => new
                {
                    p.Id,
                    FullName = $"{p.LastName} {p.FirstName} ({p.InsuranceNumber})"
                });

            ViewBag.Doctors = new SelectList(doctors, "Id", "FullName", selectedDoctorId);
            ViewBag.Patients = new SelectList(patients, "Id", "FullName", selectedPatientId);
        }
    }
}