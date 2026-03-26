//using Microsoft.AspNetCore.Mvc;
//using Microsoft.AspNetCore.Mvc.RazorPages;

//namespace CipherNotes.Pages
//{
//    public class IndexModel : PageModel
//    {
//        public string Username { get; set; }

//        public void OnGet()
//        {
//            Username = HttpContext.Session.GetString("Username");
//        }
//    }
//}
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CipherNotes.Pages
{
    public class IndexModel : PageModel
    {
        public string Username { get; set; }

        public IActionResult OnGet()
        {
            Username = HttpContext.Session.GetString("Username");

            // Optional: redirect to login if not logged in
            // if (string.IsNullOrEmpty(Username))
            //     return RedirectToPage("/Login");

            return Page();
        }
    }
}