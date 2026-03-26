using CipherNotes.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CipherNotes.Pages
{
    public class RegisterModel : PageModel
    {
        private readonly AuthService _auth;

        public RegisterModel(AuthService auth)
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
            var success = await _auth.RegisterAsync(Username, Password);

            if (!success)
            {
                Message = "User already exists";
                return Page();
            }

            Message = "User registered successfully!";
            Username = "";
            Password = "";

            return Page(); // show success message
        }
    }
}