using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CipherNotes.Pages
{
    public class PageProtectionModel : PageModel
    {
        public void OnGet()
        {
            if (HttpContext.Session.GetString("UserId") == null)
            {
                Response.Redirect("/Login");
            }
        }
    }
}
