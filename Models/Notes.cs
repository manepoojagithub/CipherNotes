namespace CipherNotes.Models
{
    public class Notes
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        public string Title { get; set; }

        public string EncryptedContent { get; set; }
        public string DecryptedContent { get; set; }

        public DateTime CreatedAt { get; set; }

    }
}
