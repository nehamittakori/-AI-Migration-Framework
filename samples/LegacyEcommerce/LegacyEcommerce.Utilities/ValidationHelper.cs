using System;

namespace LegacyEcommerce.Utilities
{
    // LEGACY PATTERN: Static validation helper duplicating logic from other utility classes.
    public static class ValidationHelper
    {
        public static bool IsNullOrEmpty(string value)
        {
            return string.IsNullOrEmpty(value);
        }

        public static bool IsValidPrice(decimal value)
        {
            return value >= 0m;
        }

        public static bool IsValidQuantity(int value)
        {
            return value > 0;
        }

        public static bool ValidateEmail(string value)
        {
            // LEGACY PATTERN: Intentionally duplicates StringHelper.IsValidEmail logic.
            return !string.IsNullOrEmpty(value) && value.Contains("@");
        }
    }
}
