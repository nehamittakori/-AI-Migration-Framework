using System;
using System.Configuration;

namespace LegacyEcommerce.Utilities
{
    // LEGACY PATTERN: Static configuration helper wrapping ConfigurationManager directly.
    public static class ConfigHelper
    {
        public static string GetConnectionString()
        {
            // LEGACY PATTERN: Connection string stored in AppSettings instead of a typed configuration provider.
            return ConfigurationManager.AppSettings["ConnectionString"];
        }

        public static string GetSetting(string key)
        {
            // LEGACY PATTERN: Direct static access to AppSettings.
            return ConfigurationManager.AppSettings[key];
        }

        public static int GetIntSetting(string key, int defaultValue)
        {
            // LEGACY PATTERN: Loose parsing from string-based application settings.
            var value = ConfigurationManager.AppSettings[key];
            int parsedValue;

            if (int.TryParse(value, out parsedValue))
            {
                return parsedValue;
            }

            return defaultValue;
        }
    }
}
