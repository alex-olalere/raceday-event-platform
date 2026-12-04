using System.Security.Cryptography;

namespace RaceDay___MS.Services
{
    // https://learn.microsoft.com/en-us/dotnet/api/system.security.cryptography.rfc2898derivebytes.pbkdf2
    // https://learn.microsoft.com/en-us/dotnet/api/system.security.cryptography.cryptographicoperations.fixedtimeequals
    // https://cheatsheetseries.owasp.org/cheatsheets/Password_Storage_Cheat_Sheet.html
    // https://learn.microsoft.com/en-us/aspnet/core/security/data-protection/consumer-apis/password-hashing?view=aspnetcore-10.0
    // https://stackoverflow.com/questions/4181198/how-to-hash-a-password
    // Source - https://stackoverflow.com/a/10402129
    // Posted by csharptest.net, modified by community. See post 'Timeline' for change history
    // Retrieved 2026-10-18, License - CC BY-SA 4.0
    public class PasswordHashService
    {
        private const string Prefix = "PBKDF2-SHA256";
        private const int SaltSize = 16;
        private const int KeySize = 32;
        private const int Iterations = 100_000;

        public string HashPassword(string password)
        {
            var salt = RandomNumberGenerator.GetBytes(SaltSize);

            var hash = Rfc2898DeriveBytes.Pbkdf2(
                password, salt, Iterations, HashAlgorithmName.SHA256, KeySize);

            return $"{Prefix}${Iterations}${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
        }

        public bool VerifyPassword(string password, string storedHash)
        {
            var parts = storedHash.Split('$');

            if (parts.Length != 4 ||
                parts[0] != Prefix ||
                !int.TryParse(parts[1], out var iterations))
            {
                return false;
            }

            try
            {
                var salt = Convert.FromBase64String(parts[2]);
                var expected = Convert.FromBase64String(parts[3]);

                var actual = Rfc2898DeriveBytes.Pbkdf2(
                    password, salt, iterations, HashAlgorithmName.SHA256, expected.Length);

                // Constant-time comparison prevents timing attacks
                return CryptographicOperations.FixedTimeEquals(actual, expected);
            }
            catch (FormatException)
            {
                return false;
            }
        }

    }
}


// https://learn.microsoft.com/en-us/aspnet/core/security/data-protection/consumer-apis/password-hashing?view=aspnetcore-10.0
// https://stackoverflow.com/questions/4181198/how-to-hash-a-password
// Source - https://stackoverflow.com/a/10402129
// Posted by csharptest.net, modified by community. See post 'Timeline' for change history
// Retrieved 2026-10-18, License - CC BY-SA 4.0

