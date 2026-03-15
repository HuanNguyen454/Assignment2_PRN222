using System.Collections.Generic;
using System.Threading.Tasks;
using CareBusiness.Entities;
using CareRepositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FPT_Care_Clinic.Pages.Doctors
{
    [Authorize(Roles = "Doctor")]
    public class AppointmentsModel : PageModel
    {
        private readonly IDoctorRepository _doctorRepository;
        private readonly IAppointmentRepository _appointmentRepository;

        public AppointmentsModel(IDoctorRepository doctorRepository, IAppointmentRepository appointmentRepository)
        {
            _doctorRepository = doctorRepository;
            _appointmentRepository = appointmentRepository;
        }

        public IEnumerable<Appointment> Appointments { get; set; } = new List<Appointment>();
        public Doctor? CurrentDoctor { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            var doctorName = User.Identity?.Name;
            if (string.IsNullOrEmpty(doctorName))
            {
                return RedirectToPage("/Login");
            }

            CurrentDoctor = await _doctorRepository.GetDoctorByNameAsync(doctorName);
            
            if (CurrentDoctor != null)
            {
                Appointments = await _appointmentRepository.GetAppointmentsByDoctorIdAsync(CurrentDoctor.ID);
            }

            return Page();
        }
    }
}
