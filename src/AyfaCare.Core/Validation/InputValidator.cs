using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace AyfaCare.Core.Validation
{
    /// <summary>Server-side validation rules shared by every form.</summary>
    public static class InputValidator
    {
        private static readonly Regex EmailPattern =
            new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled | RegexOptions.IgnoreCase);

        // South African numbers: 0XXXXXXXXX or +27XXXXXXXXX (spaces and dashes allowed).
        private static readonly Regex PhonePattern = new Regex(@"^(\+27|0)\d{9}$", RegexOptions.Compiled);

        public const int MinPasswordLength = 8;

        public static bool IsValidEmail(string email) =>
            !string.IsNullOrWhiteSpace(email) && email.Length <= 256 && EmailPattern.IsMatch(email.Trim());

        public static bool IsValidPhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone)) return false;
            string digits = phone.Replace(" ", "").Replace("-", "");
            return PhonePattern.IsMatch(digits);
        }

        /// <summary>Returns the reasons a password is too weak; an empty list means it is acceptable.</summary>
        public static IReadOnlyList<string> PasswordProblems(string password)
        {
            var problems = new List<string>();
            if (string.IsNullOrEmpty(password) || password.Length < MinPasswordLength)
                problems.Add($"be at least {MinPasswordLength} characters long");
            if (password == null || !password.Any(char.IsUpper))
                problems.Add("contain an uppercase letter");
            if (password == null || !password.Any(char.IsLower))
                problems.Add("contain a lowercase letter");
            if (password == null || !password.Any(char.IsDigit))
                problems.Add("contain a number");
            return problems;
        }

        public static bool IsStrongPassword(string password) => PasswordProblems(password).Count == 0;

        /// <summary>A date of birth must be in the past and no more than 120 years ago.</summary>
        public static bool IsValidDateOfBirth(DateTime dateOfBirth, DateTime today) =>
            dateOfBirth.Date < today.Date && dateOfBirth.Date > today.Date.AddYears(-120);
    }
}
