using System.Collections.Generic;

namespace AyfaCare.Core.Models
{
    /// <summary>The kinds of practitioner a patient can search for.</summary>
    public static class Specialisations
    {
        public static readonly IReadOnlyList<string> All = new[]
        {
            "General Practitioner",
            "Dentist",
            "Gynaecologist",
            "Vitality Health Check",
            "Virtual Consult",
            "Clinic"
        };
    }
}
