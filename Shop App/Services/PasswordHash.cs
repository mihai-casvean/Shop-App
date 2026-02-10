using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Shop_App.Services
{
    internal class PasswordHash
    {
        public static string GenerateSalt()
        {
            byte[] saltBytes = RandomNumberGenerator.GetBytes(16);
            return Convert.ToBase64String(saltBytes);
        }

        public static string HashPassword(string password, string salt)
        {
                var combinedBytes = password + salt;
                var inputBytes = Encoding.UTF8.GetBytes(combinedBytes);
                var hashBytes = SHA256.HashData(inputBytes);
                return Convert.ToBase64String(hashBytes);
        }

        public static bool VerifyPassword(string enteredPassword, string storedHash, string salt)
        {
            var hashOfEntered = HashPassword(enteredPassword, salt);
            return hashOfEntered == storedHash;
        }

    }
}
