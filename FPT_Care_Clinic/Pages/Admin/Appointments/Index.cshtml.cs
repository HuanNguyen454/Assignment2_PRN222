using System.Collections.Generic;
using System.Threading.Tasks;
using CareBusiness.Entities;
using CareRepositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FPT_Care_Clinic.Pages.Admin.Appointments
{
    [Authorize(Roles = "Admin")]
    public class IndexModel : PageModel
    {
        private readonly IAppointmentRepository _appointmentRepository;

        public IndexModel(IAppointmentRepository appointmentRepository)
        {
            _appointmentRepository = appointmentRepository;
        }

        public IEnumerable<Appointment> Appointments { get; set; } = new List<Appointment>();

        public async Task OnGetAsync()
        {
            Appointments = await _appointmentRepository.GetAllAppointmentsAsync();
        }
    }
}
