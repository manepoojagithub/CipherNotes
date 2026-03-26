using CipherNotes.Data;
using CipherNotes.Helpers;
using CipherNotes.Models;

namespace CipherNotes.Services
{
    public class AuthService
    {
        private readonly UserRepository _repo;

        public AuthService(UserRepository repo)
        {
            _repo = repo;
        }

        public async Task<bool> RegisterAsync(string username, string password)
        {
            var existingUser = await _repo.GetUserByUsernameAsync(username);

            if (existingUser != null)
                return false;

            var user = new User
            {
                Username = username,
                PasswordHash = PasswordHelper.HashPassword(password),
                Role = "User"
            };

            await _repo.CreateUserAsync(user);
            return true;
        }

        public async Task<User?> LoginAsync(string username, string password)
        {
            var user = await _repo.GetUserByUsernameAsync(username);

            if (user == null)
                return null;

            bool isValid = PasswordHelper.VerifyPassword(password, user.PasswordHash);

            return isValid ? user : null;
        }
    }
}
