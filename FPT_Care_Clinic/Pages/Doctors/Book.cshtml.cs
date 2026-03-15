using System;
using System.Security.Claims;
using System.Threading.Tasks;
using CareBusiness.Entities;
using CareRepositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace FPT_Care_Clinic.Pages.Doctors
{
    [Authorize(Roles = "Patient")]
    public class BookModel : PageModel
    {
        private readonly IDoctorRepository _doctorRepository;
        private readonly IAppointmentRepository _appointmentRepository;

        public BookModel(IDoctorRepository doctorRepository, IAppointmentRepository appointmentRepository)
        {
            _doctorRepository = doctorRepository;
            _appointmentRepository = appointmentRepository;
        }

        public Doctor? Doctor { get; set; }

        [BindProperty(SupportsGet = true)]
        public int Id { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "Please select an appointment date.")]
        public DateTime? AppointmentDate { get; set; }

        public bool IsSuccess { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            Doctor = await _doctorRepository.GetDoctorByIdAsync(Id);
            if (Doctor == null || !Doctor.Active)
            {
                return NotFound();
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            Doctor = await _doctorRepository.GetDoctorByIdAsync(Id);
            if (Doctor == null || !Doctor.Active)
            {
                ModelState.AddModelError(string.Empty, "Doctor is not available.");
                return Page();
            }

            if (!ModelState.IsValid || !AppointmentDate.HasValue)
            {
                return Page();
            }

            // Get Patient ID from claims
            var userIdString = User.FindFirstValue("UserID");
            if (!int.TryParse(userIdString, out int patientId))
            {
                return RedirectToPage("/Login");
            }

            // Validation 1: Patient already booked this doctor on this day?
            bool alreadyBooked = await _appointmentRepository.HasPatientBookedDoctorOnDateAsync(patientId, Id, AppointmentDate.Value);
            if (alreadyBooked)
            {
                ModelState.AddModelError(string.Empty, "You have already booked this doctor on the selected date.");
                return Page();
            }

            // Validation 2: Doctor MaxPatients reached?
            int dailyCount = await _appointmentRepository.GetDailyAppointmentCountForDoctorAsync(Id, AppointmentDate.Value);
            if (dailyCount >= Doctor.MaxPatients)
            {
                ModelState.AddModelError(string.Empty, "This doctor has reached the maximum number of patients for the selected date.");
                return Page();
            }

            // Create Appointment
            var appointment = new Appointment
            {
                PatientID = patientId,
                DoctorID = Id,
                AppointmentDate = AppointmentDate.Value,
                BookingDate = DateTime.Now,
                IsCancelled = false
            };

            await _appointmentRepository.AddAppointmentAsync(appointment);

            IsSuccess = true;
            return Page();
        }
    }
}
