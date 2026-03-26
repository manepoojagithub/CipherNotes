using CipherNotes.Models;
using Microsoft.Data.SqlClient;

namespace CipherNotes.Data
{
    public class NoteRepository
    {
        private readonly DbHelper _db;

        public NoteRepository(DbHelper db)
        {
            _db = db;
        }

        //ADD NOTE
        public async Task AddNoteAsync(Notes note)
        {
            using var conn = _db.GetConnection();
            await conn.OpenAsync();

            var query = @"INSERT INTO Notes (UserId, Title, EncryptedContent, CreatedAt)
                          VALUES (@UserId, @Title, @Content, @CreatedAt)";

            using var cmd = new SqlCommand(query, conn);

            cmd.Parameters.Add("@UserId", System.Data.SqlDbType.Int).Value = note.UserId;
            cmd.Parameters.Add("@Title", System.Data.SqlDbType.NVarChar).Value = note.Title ?? "";
            cmd.Parameters.Add("@Content", System.Data.SqlDbType.NVarChar).Value = note.EncryptedContent ?? "";
            cmd.Parameters.Add("@CreatedAt", System.Data.SqlDbType.DateTime).Value = note.CreatedAt;

            await cmd.ExecuteNonQueryAsync();
        }

        //GET NOTES
        public async Task<List<Notes>> GetNotesByUserAsync(int userId)
        {
            var notes = new List<Notes>();

            using var conn = _db.GetConnection();
            await conn.OpenAsync();

            var query = "SELECT * FROM Notes WHERE UserId = @UserId";

            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.Add("@UserId", System.Data.SqlDbType.Int).Value = userId;

            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                notes.Add(new Notes
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    UserId = reader.GetInt32(reader.GetOrdinal("UserId")),
                    Title = reader["Title"]?.ToString() ?? "",
                    EncryptedContent = reader["EncryptedContent"]?.ToString() ?? "",
                    CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt"))
                });
            }

            return notes;
        }

        // DELETE NOTE
        public async Task DeleteNoteAsync(int noteId)
        {
            using var conn = _db.GetConnection();
            await conn.OpenAsync();

            var query = "DELETE FROM Notes WHERE Id = @Id";

            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.Add("@Id", System.Data.SqlDbType.Int).Value = noteId;

            await cmd.ExecuteNonQueryAsync();
        }

        //UPDATE NOTE
        public async Task UpdateNoteAsync(Notes note)
        {
            using var conn = _db.GetConnection();
            await conn.OpenAsync();

            var query = @"UPDATE Notes 
                          SET Title = @Title, EncryptedContent = @Content 
                          WHERE Id = @Id";

            using var cmd = new SqlCommand(query, conn);

            cmd.Parameters.Add("@Title", System.Data.SqlDbType.NVarChar).Value = note.Title ?? "";
            cmd.Parameters.Add("@Content", System.Data.SqlDbType.NVarChar).Value = note.EncryptedContent ?? "";
            cmd.Parameters.Add("@Id", System.Data.SqlDbType.Int).Value = note.Id;

            await cmd.ExecuteNonQueryAsync();
        }
    }
}