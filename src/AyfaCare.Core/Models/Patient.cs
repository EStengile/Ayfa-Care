using System;

namespace AyfaCare.Core.Models
{
    public class Patient : Person
    {
        public DateTime? DateOfBirth { get; set; }
        public string Gender { get; set; }

        /// <summary>Age in whole years on the given date, or null when the date of birth is unknown.</summary>
        public int? AgeOn(DateTime date)
        {
            if (DateOfBirth == null) return null;

            var dob = DateOfBirth.Value.Date;
            int age = date.Year - dob.Year;
            if (dob > date.Date.AddYears(-age)) age--;
            return age;
        }
    }
}
