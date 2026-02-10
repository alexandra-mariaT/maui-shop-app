using System.Security.Cryptography;
using System.Linq;

namespace Shop.Data.Helpers
{
    public static class PasswordHash
    {
        private const int SaltSize = 16; 
        private const int HashSize = 32;
        private const int Iterations = 10000;
        public static void CreatePasswordHash(string password, out string passwordHash, out string passwordSalt)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
            passwordSalt = Convert.ToBase64String(salt);

            using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA256))
            {
                byte[] hash = pbkdf2.GetBytes(HashSize);
                passwordHash = Convert.ToBase64String(hash);
            }
        }

        public static bool VerifyPasswordHash(string password, string storedHash, string storedSalt)
        {
            byte[] salt = Convert.FromBase64String(storedSalt);
            byte[] hash = Convert.FromBase64String(storedHash);

            using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA256))
            {
                byte[] newHash = pbkdf2.GetBytes(HashSize);
                return CryptographicOperations.FixedTimeEquals(newHash, hash);
            }
        }
    }
}