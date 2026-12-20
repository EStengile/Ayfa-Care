using System;
using System.Collections.Generic;
using System.Linq;

namespace AyfaCare.Core.Models
{
    public class Doctor : Person
    {
        public string Specialisation { get; set; }
        public string Hospital { get; set; }
        public string LicenceNumber { get; set; }

        /// <summary>Site-relative path to the profile photo, e.g. "~/Uploads/DoctorPhotos/abc.jpg".</summary>
        public string PhotoPath { get; set; }

        public string DisplayName => "Dr. " + FullName;

        private readonly List<TimeSlot> _slots = new List<TimeSlot>();

        public IReadOnlyList<TimeSlot> Slots => _slots;

        /// <summary>
        /// Adds a slot to this doctor's availability.
        /// Throws if it overlaps an existing slot on the same day.
        /// </summary>
        public void AddSlot(TimeSlot slot)
        {
            if (slot == null) throw new ArgumentNullException(nameof(slot));

            var clash = _slots.FirstOrDefault(s => s.Overlaps(slot));
            if (clash != null)
                throw new InvalidOperationException($"The slot {slot} overlaps the existing slot {clash}.");

            slot.DoctorId = Id;
            _slots.Add(slot);
        }

        /// <summary>Open slots on the given day, earliest first.</summary>
        public IEnumerable<TimeSlot> AvailableSlotsOn(DateTime date) =>
            _slots.Where(s => s.Date == date.Date && s.IsAvailable).OrderBy(s => s.StartTime);
    }
}
