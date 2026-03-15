using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CareBusiness.Entities;
using CareRepositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FPT_Care_Clinic.Pages.Doctors
{
    [Authorize(Roles = "Patient")]
    public class SearchModel : PageModel
    {
        private readonly IDoctorRepository _doctorRepository;

        public SearchModel(IDoctorRepository doctorRepository)
        {
            _doctorRepository = doctorRepository;
        }

        [BindProperty(SupportsGet = true)]
        public string SearchKeyword { get; set; }

        public IEnumerable<Doctor> Doctors { get; set; } = new List<Doctor>();

        public async Task<IActionResult> OnGetAsync()
        {
            var doctors = await _doctorRepository.SearchDoctorsAsync(SearchKeyword);
            Doctors = doctors.Where(d => d.Active).ToList(); // Only active doctors should be shown
            return Page();
        }
    }
}
