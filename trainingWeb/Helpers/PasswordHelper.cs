using System;
using System.Security.Cryptography;

namespace tuqa13724App.trainingWeb.Helpers
{
    public static class PasswordHelper
    {
        private const int SaltSize = 16;
        private const int HashSize = 32;
        private const int Iterations = 100000;



        public static string HashPassword(string password)
        {
            byte[] salt = new byte[SaltSize];

            using (var rng =
                   RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }


            using (var pbkdf2 =
                   new Rfc2898DeriveBytes(
                       password,
                       salt,
                       Iterations))
            {
                byte[] hash =
                    pbkdf2.GetBytes(HashSize);


                return
                    "PBKDF2" +
                    "|" +
                    Iterations +
                    "|" +
                    Convert.ToBase64String(salt) +
                    "|" +
                    Convert.ToBase64String(hash);
            }
        }


        public static bool VerifyPassword(
            string password,
            string storedHash)
        {
            if (string.IsNullOrWhiteSpace(
                storedHash))
            {
                return false;
            }


            string[] parts =
                storedHash.Split('|');


            if (parts.Length != 4)
            {
                return false;
            }


            if (!string.Equals(
                parts[0],
                "PBKDF2",
                StringComparison.Ordinal))
            {
                return false;
            }


            int iterations;

            if (!int.TryParse(
                parts[1],
                out iterations))
            {
                return false;
            }


            byte[] salt;

            byte[] storedPasswordHash;


            try
            {
                salt =
                    Convert.FromBase64String(
                        parts[2]);

                storedPasswordHash =
                    Convert.FromBase64String(
                        parts[3]);
            }
            catch
            {
                return false;
            }


            using (var pbkdf2 =
                   new Rfc2898DeriveBytes(
                       password,
                       salt,
                       iterations))
            {
                byte[] computedHash =
                    pbkdf2.GetBytes(
                        storedPasswordHash.Length);


                return FixedTimeEquals(
                    computedHash,
                    storedPasswordHash);
            }
        }



        private static bool FixedTimeEquals(
            byte[] a,
            byte[] b)
        {
            if (a == null ||
                b == null ||
                a.Length != b.Length)
            {
                return false;
            }


            int result = 0;


            for (int i = 0;
                 i < a.Length;
                 i++)
            {
                result |=
                    a[i] ^ b[i];
            }


            return result == 0;
        }
    }
}