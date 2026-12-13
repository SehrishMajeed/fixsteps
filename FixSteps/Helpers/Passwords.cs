using System;
using System.Security.Cryptography;

namespace FixSteps.Helpers
{
    public static class Passwords
    {
        private const int Iterations = 210000;
        public static string Hash(string password)
        {
            var salt = new byte[16];
            using (var rng = RandomNumberGenerator.Create()) rng.GetBytes(salt);
            using (var derive = new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA256))
                return "pbkdf2-sha256$" + Iterations + "$" + Convert.ToBase64String(salt) + "$" + Convert.ToBase64String(derive.GetBytes(32));
        }
        public static bool Verify(string password, string stored)
        {
            try
            {
                var parts = stored.Split('$');
                if (parts.Length != 4 || parts[0] != "pbkdf2-sha256") return false;
                int iterations = int.Parse(parts[1]);
                if (iterations < 100000 || iterations > 2000000) return false;
                var expected = Convert.FromBase64String(parts[3]);
                using (var derive = new Rfc2898DeriveBytes(password, Convert.FromBase64String(parts[2]), iterations, HashAlgorithmName.SHA256))
                {
                    var actual = derive.GetBytes(32);
                    int difference = actual.Length ^ expected.Length;
                    for (int i = 0; i < Math.Min(actual.Length, expected.Length); i++) difference |= actual[i] ^ expected[i];
                    return difference == 0;
                }
            }
            catch (FormatException) { return false; }
        }
    }
}
