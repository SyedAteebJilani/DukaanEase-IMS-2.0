using System;
using System.Security.Cryptography;
using System.Threading.Tasks;
using DukaanEase.Data;
using DukaanEase.Models;
using Microsoft.AspNetCore.Cryptography.KeyDerivation;
using Microsoft.EntityFrameworkCore;

namespace DukaanEase.Services
{
    public class AuthService
    {
        private readonly AppDbContext _context;

        public AuthService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<User> Register(string username, string password, string role)
        {
            if (await _context.Users.AnyAsync(u => u.Username == username))
            {
                throw new Exception("Username already exists.");
            }

            byte[] salt = GenerateSalt();

            string saltStr = Convert.ToBase64String(salt);
            string hashStr = HashPassword(password, salt);

            var user = new User
            {
                Username = username,
                PasswordHash = hashStr,
                Salt = saltStr,
                Role = role,
                IsActive = true
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task<User> ValidateUser(string username, string password)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == username);
            if (user == null || !user.IsActive)
                return null;

            byte[] salt = Convert.FromBase64String(user.Salt);
            string hashStr = HashPassword(password, salt);

            if (user.PasswordHash == hashStr)
                return user;

            return null;
        }

        public byte[] GenerateSalt()
        {
            byte[] salt = new byte[128 / 8];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }
            return salt;
        }

        public string HashPassword(string password, byte[] salt)
        {
            string hashed = Convert.ToBase64String(KeyDerivation.Pbkdf2(
                password: password,
                salt: salt,
                prf: KeyDerivationPrf.HMACSHA256,
                iterationCount: 100000,
                numBytesRequested: 256 / 8));
            return hashed;
        }
    }
}
