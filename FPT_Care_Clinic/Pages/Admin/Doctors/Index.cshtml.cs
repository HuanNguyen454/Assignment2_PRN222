using System.Collections.Generic;
using System.Threading.Tasks;
using CareBusiness.Entities;
using CareRepositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FPT_Care_Clinic.Pages.Admin.Doctors
{
    [Authorize(Roles = "Admin")]
    public class IndexModel : PageModel
    {
        private readonly IDoctorRepository _doctorRepository;

        public IndexModel(IDoctorRepository doctorRepository)
        {
            _doctorRepository = doctorRepository;
        }

        public IEnumerable<Doctor> Doctors { get; set; } = new List<Doctor>();

        public async Task OnGetAsync()
        {
            Doctors = await _doctorRepository.GetAllDoctorsAsync();
        }
    }
}
