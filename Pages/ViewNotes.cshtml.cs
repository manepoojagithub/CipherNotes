using CipherNotes.Data;
using CipherNotes.Helpers;
using CipherNotes.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CipherNotes.Pages
{
    public class ViewNotesModel : PageModel
    {
        private readonly NoteRepository _repo;

        public List<Notes> NotesList { get; set; }

        public ViewNotesModel(NoteRepository repo)
        {
            _repo = repo;
        }

        public async Task<IActionResult> OnGetAsync()
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToPage("/Login");
            }

            NotesList = await _repo.GetNotesByUserAsync(userId.Value);

            NotesList.ForEach(n =>
                n.DecryptedContent = EncryptionHelper.Decrypt(n.EncryptedContent)
            );

            return Page();
        }

        // UPDATE
        public async Task<IActionResult> OnPostUpdateAsync(int id, string title, string content)
        {
            var note = new Notes
            {
                Id = id,
                Title = title,
                EncryptedContent = EncryptionHelper.Encrypt(content)
            };

            await _repo.UpdateNoteAsync(note);

            return new JsonResult(new { success = true });
        }

        // DELETE
        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            await _repo.DeleteNoteAsync(id);
            return new JsonResult(new { success = true });
        }
    }
}