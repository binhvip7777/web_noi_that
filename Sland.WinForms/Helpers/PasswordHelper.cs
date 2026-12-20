using System;
using System.Security.Cryptography;

namespace Sland.WinForms.Helpers
{
    public sealed class PasswordVerificationResult
    {
        public bool Success { get; set; }
        public bool NeedsRehash { get; set; }
        public bool HasInvalidStoredPassword { get; set; }
    }

    public static class PasswordHelper
    {
        public static string Hash(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password, 10);
        }

        public static bool Verify(string password, string storedPassword)
        {
            return VerifyDetailed(password, storedPassword).Success;
        }

        public static PasswordVerificationResult VerifyDetailed(string password, string storedPassword)
        {
            if (string.IsNullOrWhiteSpace(storedPassword))
            {
                return new PasswordVerificationResult { HasInvalidStoredPassword = true };
            }

            if (IsBcryptHash(storedPassword))
            {
                try
                {
                    var normalized = NormalizeBcryptHash(storedPassword);
                    return new PasswordVerificationResult
                    {
                        Success = BCrypt.Net.BCrypt.Verify(password, normalized)
                    };
                }
                catch
                {
                    return new PasswordVerificationResult { HasInvalidStoredPassword = true };
                }
            }

            if (LooksLikeLegacyPbkdf2(storedPassword))
            {
                try
                {
                    var success = VerifyLegacyPbkdf2(password, storedPassword);
                    return new PasswordVerificationResult
                    {
                        Success = success,
                        NeedsRehash = success
                    };
                }
                catch
                {
                    return new PasswordVerificationResult { HasInvalidStoredPassword = true };
                }
            }

            var isPlainTextMatch = string.Equals(password, storedPassword, StringComparison.Ordinal);
            return new PasswordVerificationResult
            {
                Success = isPlainTextMatch,
                NeedsRehash = isPlainTextMatch
            };
        }

        private static bool IsBcryptHash(string storedPassword)
        {
            return storedPassword.StartsWith("$2a$", StringComparison.Ordinal)
                || storedPassword.StartsWith("$2b$", StringComparison.Ordinal)
                || storedPassword.StartsWith("$2y$", StringComparison.Ordinal);
        }

        private static string NormalizeBcryptHash(string storedPassword)
        {
            return storedPassword.StartsWith("$2y$", StringComparison.Ordinal)
                ? "$2a$" + storedPassword.Substring(4)
                : storedPassword;
        }

        private static bool LooksLikeLegacyPbkdf2(string storedPassword)
        {
            return storedPassword.StartsWith("PBKDF2$", StringComparison.OrdinalIgnoreCase);
        }

        private static bool VerifyLegacyPbkdf2(string password, string storedPassword)
        {
            var parts = storedPassword.Split('$');
            if (parts.Length < 4)
            {
                return false;
            }

            int iterations;
            if (!int.TryParse(parts[1], out iterations) || iterations <= 0)
            {
                return false;
            }

            var salt = Convert.FromBase64String(parts[2]);
            var expectedHash = Convert.FromBase64String(parts[3]);

            return VerifyPbkdf2(password, salt, expectedHash, iterations, HashAlgorithmName.SHA256)
                || VerifyPbkdf2(password, salt, expectedHash, iterations, HashAlgorithmName.SHA1)
                || VerifyPbkdf2(password, salt, expectedHash, iterations, HashAlgorithmName.SHA512);
        }

        private static bool VerifyPbkdf2(string password, byte[] salt, byte[] expectedHash, int iterations, HashAlgorithmName algorithm)
        {
            using (var deriveBytes = new Rfc2898DeriveBytes(password, salt, iterations, algorithm))
            {
                var actual = deriveBytes.GetBytes(expectedHash.Length);
                return FixedTimeEquals(actual, expectedHash);
            }
        }

        private static bool FixedTimeEquals(byte[] left, byte[] right)
        {
            if (left == null || right == null || left.Length != right.Length)
            {
                return false;
            }

            var diff = 0;
            for (var i = 0; i < left.Length; i++)
            {
                diff |= left[i] ^ right[i];
            }

            return diff == 0;
        }
    }
}
