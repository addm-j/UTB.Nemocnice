using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using UTB.Nemocnice.Application.Abstraction;
using UTB.Nemocnice.Application.ViewModels;
using UTB.Nemocnice.Domain.Entities.Enums;

namespace UTB.Nemocnice.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = $"{nameof(Roles.Admin)}, {nameof(Roles.Doctor)}")]
    public class MedicalRecordController : Controller
    {
        private readonly IMedicalRecordAppService _medicalRecordAppService;
        private readonly IPatientAppService _patientAppService;
        private readonly IDoctorAppService _doctorAppService;
        private readonly IAppointmentAppService _appointmentAppService;

        public MedicalRecordController(
            IMedicalRecordAppService medicalRecordAppService,
            IPatientAppService patientAppService,
            IDoctorAppService doctorAppService,
            IAppointmentAppService appointmentAppService)
        {
            _medicalRecordAppService = medicalRecordAppService;
            _patientAppService = patientAppService;
            _doctorAppService = doctorAppService;
            _appointmentAppService = appointmentAppService;
        }

        [HttpGet]
        public async Task<IActionResult> Select()
        {
            var records = (await _medicalRecordAppService.SelectAll()).ToList();
            return View(records);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await SetSelectLists();
            var model = new MedicalRecordViewModel
            {
                Date = DateTime.Now
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MedicalRecordViewModel model)
        {
            if (ModelState.IsValid)
            {
                await _medicalRecordAppService.Create(model);
                return RedirectToAction(nameof(Select));
            }

            await SetSelectLists(model.PatientId, model.DoctorId, model.AppointmentId);
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var model = await _medicalRecordAppService.SelectViewModelById(id);
            if (model == null)
            {
                return NotFound();
            }

            await SetSelectLists(model.PatientId, model.DoctorId, model.AppointmentId);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(MedicalRecordViewModel model)
        {
            if (ModelState.IsValid)
            {
                bool edited = await _medicalRecordAppService.Edit(model);
                if (!edited)
                {
                    return NotFound();
                }
                return RedirectToAction(nameof(Select));
            }

            await SetSelectLists(model.PatientId, model.DoctorId, model.AppointmentId);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            await _medicalRecordAppService.Delete(id);
            return RedirectToAction(nameof(Select));
        }

        private async Task SetSelectLists(int? selectedPatientId = null, int? selectedDoctorId = null, int? selectedAppointmentId = null)
        {
            var patients = (await _patientAppService.SelectAll())
                .Select(p => new
                {
                    p.Id,
                    FullName = $"{p.LastName} {p.FirstName} ({p.InsuranceNumber})"
                });

            var doctors = (await _doctorAppService.SelectAll())
                .Select(d => new
                {
                    d.Id,
                    FullName = $"MUDr. {d.FirstName} {d.LastName} ({d.Specialization})"
                });

            var appointments = (await _appointmentAppService.SelectAll())
                .Select(a => new
                {
                    a.Id,
                    Description = $"{a.DateTime:dd.MM.yyyy HH:mm} – {(a.Patient != null ? $"{a.Patient.FirstName} {a.Patient.LastName}" : "Volný")} (MUDr. {a.Doctor?.LastName})"
                });

            ViewBag.Patients = new SelectList(patients, "Id", "FullName", selectedPatientId);
            ViewBag.Doctors = new SelectList(doctors, "Id", "FullName", selectedDoctorId);
            ViewBag.Appointments = new SelectList(appointments, "Id", "Description", selectedAppointmentId);
        }
    }
}