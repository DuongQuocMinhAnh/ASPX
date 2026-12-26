using System;
using System.Security.Cryptography;

namespace BaocaoASPX.Controllers.Helpers
{
    public static class SecurityHelper
    {
        private const int SaltSize = 16;
        private const int HashSize = 32;
        private const int Iterations = 10000;

        /// <summary>
        /// Băm mật khẩu kèm salt ngẫu nhiên. Định dạng trả về: "{saltBase64}:{hashBase64}"
        /// </summary>
        public static string HashPassword(string password)
        {
            if (string.IsNullOrEmpty(password))
            {
                throw new ArgumentException("Mật khẩu không được để trống.", nameof(password));
            }

            byte[] salt = new byte[SaltSize];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, Iterations))
            {
                byte[] hash = pbkdf2.GetBytes(HashSize);
                return Convert.ToBase64String(salt) + ":" + Convert.ToBase64String(hash);
            }
        }

        /// <summary>
        /// Đối chiếu mật khẩu người dùng nhập với chuỗi hash lưu trong DB.
        /// </summary>
        public static bool VerifyPassword(string password, string storedHash)
        {
            if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(storedHash))
            {
                return false;
            }

            string[] parts = storedHash.Split(':');
            if (parts.Length != 2)
            {
                return false;
            }

            try
            {
                byte[] salt = Convert.FromBase64String(parts[0]);
                byte[] expectedHash = Convert.FromBase64String(parts[1]);

                using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, Iterations))
                {
                    byte[] computedHash = pbkdf2.GetBytes(expectedHash.Length);
                    int diff = 0;
                    for (int i = 0; i < expectedHash.Length; i++)
                    {
                        diff |= computedHash[i] ^ expectedHash[i];
                    }
                    return diff == 0;
                }
            }
            catch (FormatException)
            {
                return false;
            }
        }
    }
}