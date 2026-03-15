using System;
using System.Security.Claims;
using System.Threading.Tasks;
using CareBusiness.Entities;
using CareRepositories;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using Microsoft.AspNetCore.Http;

namespace FPT_Care_Clinic.Pages
{
    public class LoginModel : PageModel
    {
        private readonly IUserRepository _userRepository;
        private readonly ISessionRepository _sessionRepository;

        public LoginModel(IUserRepository userRepository, ISessionRepository sessionRepository)
        {
            _userRepository = userRepository;
            _sessionRepository = sessionRepository;
        }

        [BindProperty]
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [BindProperty]
        [Required]
        public string Password { get; set; } = string.Empty;

        public IActionResult OnGet()
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                var role = User.FindFirstValue(ClaimTypes.Role);
                if (role == "Admin") return RedirectToPage("/Admin/Doctors/Index");
                return RedirectToPage("/Doctors/Search");
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var user = await _userRepository.GetUserByEmailAsync(Email);
            
            // For simplicity in this assignment, comparing raw password 
            // (assume DB stores raw if not specified, otherwise change to Hash)
            if (user == null || user.Password != Password)
            {
                ModelState.AddModelError(string.Empty, "Invalid email or password.");
                return Page();
            }

            // Create Session Context
            var sessionId = Guid.NewGuid().ToString();
            var sessionRecord = new Session
            {
                SessionID = sessionId,
                UserID = user.ID,
                Role = user.Role,
                ExpiresAt = DateTime.UtcNow.AddHours(2)
            };
            
            await _sessionRepository.CreateSessionAsync(sessionRecord);

            // Set Auth Cookie
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.FullName),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role),
                new Claim("SessionID", sessionId),
                new Claim("UserID", user.ID.ToString())
            };

            var identity = new ClaimsIdentity(claims, "MyAppCookieAuth");
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync("MyAppCookieAuth", principal, new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = DateTime.UtcNow.AddHours(2)
            });

            HttpContext.Session.SetString("SessionID", sessionId);

            if (user.Role == "Admin")
            {
                return RedirectToPage("/Admin/Doctors/Index");
            }
            else if (user.Role == "Doctor")
            {
                return RedirectToPage("/Doctors/Appointments");
            }
            
            return RedirectToPage("/Doctors/Search");
        }
    }
}
