using System.Text.RegularExpressions;

namespace Sland.WinForms.Helpers
{
    public static class ValidationHelper
    {
        public static bool HasRequiredText(params string[] values)
        {
            if (values == null || values.Length == 0)
            {
                return false;
            }

            foreach (var value in values)
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    return false;
                }
            }

            return true;
        }

        public static bool IsValidEmail(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return false;
            }

            return Regex.IsMatch(value.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }

        public static bool IsValidPhone(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return false;
            }

            return Regex.IsMatch(value.Trim(), @"^[0-9+\-\s]{8,20}$");
        }
    }
}
