using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using CareBusiness.Entities;
using CareRepositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FPT_Care_Clinic.Pages.Admin.Doctors
{
    [Authorize(Roles = "Admin")]
    public class AddModel : PageModel
    {
        private readonly IDoctorRepository _doctorRepository;
        private readonly IUserRepository _userRepository;

        public AddModel(IDoctorRepository doctorRepository, IUserRepository userRepository)
        {
            _doctorRepository = doctorRepository;
            _userRepository = userRepository;
        }

        [BindProperty]
        public Doctor Doctor { get; set; } = new Doctor();

        [BindProperty]
        [Required]
        [EmailAddress]
        [Display(Name = "Doctor Login Email")]
        public string Email { get; set; } = string.Empty;

        [BindProperty]
        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "Doctor Login Password")]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters long.")]
        public string Password { get; set; } = string.Empty;

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            if (Doctor.MaxPatients < 0)
            {
                ModelState.AddModelError("Doctor.MaxPatients", "MaxPatients must be >= 0.");
                return Page();
            }

            // Ensure LicenseNumber is unique
            bool isUnique = await _doctorRepository.IsLicenseNumberUniqueAsync(Doctor.LicenseNumber);
            if (!isUnique)
            {
                ModelState.AddModelError("Doctor.LicenseNumber", "License Number already exists.");
                return Page();
            }

            // Ensure Email is unique
            var existingUser = await _userRepository.GetUserByEmailAsync(Email);
            if (existingUser != null)
            {
                ModelState.AddModelError("Email", "A user with this email already exists.");
                return Page();
            }

            // 1. Create User account for Doctor
            var newUser = new User
            {
                FullName = Doctor.DoctorName,
                Email = Email,
                Password = Password,
                Role = "Doctor",
                CreatedAt = System.DateTime.UtcNow
            };
            await _userRepository.AddUserAsync(newUser);

            // 2. Create Doctor profile
            Doctor.Active = true;
            await _doctorRepository.AddDoctorAsync(Doctor);

            // Set success message 
            TempData["SuccessMessage"] = $"Doctor {Doctor.DoctorName} added successfully with login account.";
            return RedirectToPage("./Index");
        }
    }
}
