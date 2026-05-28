using System;
using System.Security.Cryptography;
using System.Text;

namespace LegacyEcommerce.Utilities
{
    // LEGACY PATTERN: Static utility class with mixed string and formatting responsibilities.
    public static class StringHelper
    {
        public static string HashPassword(string value)
        {
            // LEGACY PATTERN: Simple SHA256 hashing without salting or a modern password hasher.
            var input = value ?? string.Empty;
            var inputBytes = Encoding.UTF8.GetBytes(input);

            using (var sha256 = SHA256.Create())
            {
                var hashBytes = sha256.ComputeHash(inputBytes);
                var builder = new StringBuilder();

                foreach (var hashByte in hashBytes)
                {
                    builder.Append(hashByte.ToString("X2"));
                }

                return builder.ToString();
            }
        }

        public static string TruncateString(string value, int maxLength)
        {
            if (string.IsNullOrEmpty(value) || maxLength < 0)
            {
                return value;
            }

            if (value.Length <= maxLength)
            {
                return value;
            }

            return value.Substring(0, maxLength);
        }

        public static bool IsValidEmail(string value)
        {
            // LEGACY PATTERN: Very simple email validation.
            return !string.IsNullOrEmpty(value) && value.Contains("@");
        }

        public static string FormatCurrency(decimal amount)
        {
            // LEGACY PATTERN: Hard-coded currency symbol and formatting.
            return "$" + amount.ToString("N2");
        }
    }
}
