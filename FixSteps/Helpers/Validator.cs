using System;
using System.Linq;
using System.Text.RegularExpressions;

namespace FixSteps.Helpers
{
    public sealed class ValidationException : Exception
    {
        public string Field { get; private set; }
        public ValidationException(string field, string message) : base(message) { Field = field; }
    }
    public static class Validator
    {
        public static string Required(string value, string field, int maximum)
        {
            value = (value ?? "").Trim();
            if (value.Length == 0 || value.Length > maximum)
                throw new ValidationException(field, field + " is required (maximum " + maximum + " characters).");
            return value;
        }
        public static string Optional(string value, string field, int maximum)
        {
            value = (value ?? "").Trim();
            if (value.Length > maximum) throw new ValidationException(field, field + " is too long.");
            return value;
        }
        public static string Phone(string value)
        {
            var compact = Regex.Replace(value ?? "", @"[\s-]", "");
            if (!Regex.IsMatch(compact, @"^(?:\+92|0)3[0-9]{9}$"))
                throw new ValidationException("Phone", "Enter a Pakistani mobile number, e.g. 0300-1234567.");
            return compact.StartsWith("0") ? "+92" + compact.Substring(1) : compact;
        }
        public static string Name(string value)
        {
            value = Required(value, "FullName", 60);
            if (!Regex.IsMatch(value, @"^[\p{L}][\p{L} .'-]{2,59}$"))
                throw new ValidationException("FullName", "Use 3–60 letters, spaces, apostrophes, dots or hyphens.");
            return value;
        }
        public static string Email(string value)
        {
            value = Optional(value, "Email", 80);
            if (value.Length > 0 && !Regex.IsMatch(value, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                throw new ValidationException("Email", "Enter a valid email address or leave it blank.");
            return value;
        }
        public static bool IsValidImei(string value)
        {
            if (value == null || !Regex.IsMatch(value, @"^[0-9]{15}$")) return false;
            if (value.All(c => c == '0')) return false;
            int sum = 0;
            for (int i = 0; i < value.Length; i++)
            {
                int digit = value[i] - '0';
                if (i % 2 == 1) { digit *= 2; if (digit > 9) digit -= 9; }
                sum += digit;
            }
            return sum % 10 == 0;
        }
    }
}
