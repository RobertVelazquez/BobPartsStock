using System;
using System.Security.Cryptography;
using System.Text;

namespace BobPartsStock.Utilities
{
    /// <summary>
    /// Provee métodos para hashear y verificar contraseñas usando SHA-256 + salt aleatorio.
    /// Formato almacenado: "salt:hash" (ambos en Base64).
    /// </summary>
    public static class PasswordHelper
    {
        private const int SaltSize = 16; // bytes

        /// <summary>
        /// Genera un hash seguro para la contraseña dada.
        /// Retorna una cadena en formato "salt:hash" para guardar en la BD.
        /// </summary>
        public static string HashPassword(string plainPassword)
        {
            // Generar salt aleatorio
            byte[] saltBytes = new byte[SaltSize];
            using (var rng = new RNGCryptoServiceProvider())
                rng.GetBytes(saltBytes);

            string salt = Convert.ToBase64String(saltBytes);
            string hash = ComputeHash(plainPassword, salt);

            return $"{salt}:{hash}";
        }

        /// <summary>
        /// Verifica si la contraseña en texto plano coincide con el valor almacenado.
        /// Acepta tanto el nuevo formato "salt:hash" como contraseñas antiguas en texto plano
        /// (para facilitar la migración en bases de datos existentes).
        /// </summary>
        public static bool VerifyPassword(string plainPassword, string storedValue)
        {
            if (string.IsNullOrEmpty(storedValue))
                return false;

            // Nuevo formato: "salt:hash"
            int separatorIndex = storedValue.IndexOf(':');
            if (separatorIndex > 0)
            {
                string salt = storedValue.Substring(0, separatorIndex);
                string storedHash = storedValue.Substring(separatorIndex + 1);
                string computedHash = ComputeHash(plainPassword, salt);
                return computedHash == storedHash;
            }

            // Formato legado: texto plano (solo durante la migración)
            return plainPassword == storedValue;
        }

        /// <summary>
        /// Indica si el valor almacenado ya está en el nuevo formato hasheado.
        /// Útil para detectar contraseñas legadas que deben migrarse.
        /// </summary>
        public static bool IsHashed(string storedValue)
        {
            if (string.IsNullOrEmpty(storedValue)) return false;
            return storedValue.Contains(":");
        }

        private static string ComputeHash(string password, string salt)
        {
            byte[] inputBytes = Encoding.UTF8.GetBytes(password + salt);
            using (var sha256 = SHA256.Create())
            {
                byte[] hashBytes = sha256.ComputeHash(inputBytes);
                return Convert.ToBase64String(hashBytes);
            }
        }
    }
}
