using CipherNotes.Models;
using Microsoft.Data.SqlClient;

namespace CipherNotes.Data
{
    public class UserRepository
    {
        private readonly DbHelper _db;

        public UserRepository(DbHelper db)
        {
            _db = db;
        }

        public async Task CreateUserAsync(User user)//new user create
        {
            using var conn = _db.GetConnection();//Database connected
            await conn.OpenAsync();

            var query = "INSERT INTO Users (Username, PasswordHash, Role) VALUES (@Username, @PasswordHash, @Role)";

            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Username", user.Username);
            cmd.Parameters.AddWithValue("@PasswordHash", user.PasswordHash);
            cmd.Parameters.AddWithValue("@Role", user.Role);

            await cmd.ExecuteNonQueryAsync();
        }

        public async Task<User?> GetUserByUsernameAsync(string name)
        {
            using var conn = _db.GetConnection();
            await conn.OpenAsync();

            var query = "SELECT * FROM Users WHERE Username = @Username";

            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Username", name);//SQL Injection

            using var reader = await cmd.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new User
                {
                    Id = (int)reader["Id"],
                    Username = reader["Username"].ToString(),
                    PasswordHash = reader["PasswordHash"].ToString(),
                    Role = reader["Role"].ToString()
                };
            }

            return null;
        }


    }
}
