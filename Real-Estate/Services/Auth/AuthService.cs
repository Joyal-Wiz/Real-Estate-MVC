using Microsoft.EntityFrameworkCore;
using Real_Estate.Enums;
using Real_Estate.Models;
using RealEstate.Data;
using System.Security.Cryptography;
using System.Text;

namespace Real_Estate.Services.Auth
{
    public class AuthService : IAuthService
    {
        private readonly ApplicationDbContext _context;

        public AuthService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<User> RegisterAsync(string name, string email, string password, string role)
        {
            if (await _context.Users.AnyAsync(x => x.Email == email))
                throw new Exception("User already exists");

            var user = new User
            {
                Name = name,
                Email = email,
                PasswordHash = HashPassword(password),
                Role = Enum.Parse<UserRole>(role)
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return user;
        }

        public async Task<User> LoginAsync(string email, string password)
        {
            var user = await _context.Users.FirstOrDefaultAsync(x => x.Email == email);

            if (user == null || user.PasswordHash != HashPassword(password))
                throw new Exception("Invalid credentials");

            return user;
        }

        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }
    }
}
