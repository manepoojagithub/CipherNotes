using CipherNotes.Data;
using CipherNotes.Helpers;
using CipherNotes.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CipherNotes.Pages
{
    public class AddNoteModel : PageModel
    {
        private readonly NoteRepository _repo;

        public AddNoteModel(NoteRepository repo) => _repo = repo;

        [BindProperty] public string Title { get; set; }
        [BindProperty] public string Content { get; set; }
        public string Message { get; set; }

        public IActionResult OnGet()
        {
            // Ensure user logged in
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToPage("/Login");
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToPage("/Login");

            var note = new Notes
            {
                UserId = userId.Value,
                Title = Title,
                EncryptedContent = EncryptionHelper.Encrypt(Content),
                CreatedAt = DateTime.Now
            };

            await _repo.AddNoteAsync(note);
            Message = "Note added successfully!";
            Title = "";
            Content = "";

            return Page();
        }
    }
}