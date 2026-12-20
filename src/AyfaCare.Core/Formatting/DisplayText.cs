using System;
using System.Linq;

namespace AyfaCare.Core.Formatting
{
    /// <summary>Small display helpers used by the portal screens.</summary>
    public static class DisplayText
    {
        private static readonly string[] SurnameParticles = { "van", "der", "den", "de", "du", "le", "la", "von", "da" };

        /// <summary>"Lerato Khumalo" -> "LK", "Sipho" -> "S", blank -> "?".</summary>
        public static string Initials(string fullName)
        {
            if (string.IsNullOrWhiteSpace(fullName)) return "?";

            var parts = fullName.Split(new[] { ' ', '-' }, StringSplitOptions.RemoveEmptyEntries);
            string initials = parts.Length == 1
                ? parts[0].Substring(0, 1)
                : parts.First().Substring(0, 1) + parts.Last().Substring(0, 1);
            return initials.ToUpperInvariant();
        }

        /// <summary>The first word of a name, for friendly greetings ("Welcome back, Lerato").</summary>
        public static string FirstName(string fullName) =>
            string.IsNullOrWhiteSpace(fullName) ? "" : fullName.Trim().Split(' ')[0];

        /// <summary>The last word of a name ("Naledi Mokoena" -> "Mokoena"), for "Dr Mokoena".</summary>
        public static string LastName(string fullName)
        {
            if (string.IsNullOrWhiteSpace(fullName)) return "";
            var parts = fullName.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            int start = parts.Length - 1;
            // Keep surname particles: "Pieter van Wyk" -> "van Wyk", "Anna du Plessis" -> "du Plessis".
            while (start > 1 && SurnameParticles.Contains(parts[start - 1].ToLowerInvariant())) start--;
            return string.Join(" ", parts, start, parts.Length - start);
        }

        /// <summary>"Today at 14:27", "Yesterday at 16:05", "Tomorrow at 09:00" or "20 Dec 2026 at 09:14".</summary>
        public static string RelativeDateTime(DateTime when, DateTime now)
        {
            string time = when.ToString("HH:mm", System.Globalization.CultureInfo.InvariantCulture);
            int days = (when.Date - now.Date).Days;
            if (days == 0) return "Today at " + time;
            if (days == -1) return "Yesterday at " + time;
            if (days == 1) return "Tomorrow at " + time;
            return when.ToString("d MMM yyyy", System.Globalization.CultureInfo.InvariantCulture) + " at " + time;
        }

        /// <summary>"Good morning" before 12:00, "Good afternoon" before 17:00, otherwise "Good evening".</summary>
        public static string Greeting(DateTime now)
        {
            if (now.Hour < 12) return "Good morning";
            if (now.Hour < 17) return "Good afternoon";
            return "Good evening";
        }

        /// <summary>
        /// A stable avatar colour (1-5) for a name, so the same person always gets the same colour.
        /// Uses a simple deterministic hash because string.GetHashCode() differs between runs on .NET Core.
        /// </summary>
        public static int AvatarColour(string name)
        {
            if (string.IsNullOrEmpty(name)) return 1;
            int sum = 0;
            foreach (char c in name) sum = (sum * 31 + c) % 10007;
            return sum % 5 + 1;
        }
    }
}
