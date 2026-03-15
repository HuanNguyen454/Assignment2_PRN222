using System.Threading.Tasks;
using CareRepositories;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FPT_Care_Clinic.Pages
{
    public class LogoutModel : PageModel
    {
        private readonly ISessionRepository _sessionRepository;

        public LogoutModel(ISessionRepository sessionRepository)
        {
            _sessionRepository = sessionRepository;
        }

        public async Task<IActionResult> OnGetAsync()
        {
            var sessionId = HttpContext.Session.GetString("SessionID") 
                ?? User.FindFirst("SessionID")?.Value;

            if (!string.IsNullOrEmpty(sessionId))
            {
                await _sessionRepository.DeleteSessionAsync(sessionId);
            }

            // Xoá cookie authentication và session
            await HttpContext.SignOutAsync("MyAppCookieAuth");
            HttpContext.Session.Clear();

            return RedirectToPage("/Login");
        }
    }
}
