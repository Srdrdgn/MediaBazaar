using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer.Container
{
    public class PasswordTools
    {
        const int keySize = 64;
        const int iterations = 350000;

        public static string HashPasword(string password, out byte[] salt)
        {
            salt = RandomNumberGenerator.GetBytes(keySize);
            var hash = Rfc2898DeriveBytes.Pbkdf2(
                Encoding.UTF8.GetBytes(password),
                salt,
                iterations,
                HashAlgorithmName.SHA512,
                keySize);
            return Convert.ToHexString(hash);
        }

        public static bool VerifyPassword(string password, string hash, byte[] salt)
        {
            var hashToCompare = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, HashAlgorithmName.SHA512, keySize);
            return hashToCompare.SequenceEqual(Convert.FromHexString(hash));
        }

        public static bool ValidatePassword(string password)
        {
            try
            {
                if (password.Length < 8 || password.Length > 20)
                {
                    return false;
                }

                if (!password.Any(char.IsUpper))
                {
                    return false;
                }

                if (!password.Any(char.IsLower))
                {
                    return false;
                }

                if (!password.Any(char.IsDigit))
                {
                    return false;
                }

                if (!password.Any(ch => !char.IsLetterOrDigit(ch)))
                {
                    return false;
                }
            }
            catch (ArgumentException)
            {
                return false;
            }

            return true;
        }
    }
}