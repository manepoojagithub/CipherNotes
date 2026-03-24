using CipherNotes.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CipherNotes.Pages
{
    public class LoginModel : PageModel
    {
        private readonly AuthService _auth;

        public LoginModel(AuthService auth)
        {
            _auth = auth;
        }

        [BindProperty]
        public string Username { get; set; }

        [BindProperty]
        public string Password { get; set; }

        public string Message { get; set; }

        public async Task<IActionResult> OnPostAsync()
        {
            var user = await _auth.LoginAsync(Username, Password);

            if (user == null)
            {
                Message = "Invalid credentials";
                return Page();
            }

            HttpContext.Session.SetString("UserId", user.Id.ToString());
            HttpContext.Session.SetString("Role", user.Role);

            return RedirectToPage("Index");
        }
    }
}