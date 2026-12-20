using System;

namespace AyfaCare.Core.Models
{
    /// <summary>A block of time on a given day during which a doctor can see one patient.</summary>
    public class TimeSlot
    {
        public int Id { get; set; }
        public int DoctorId { get; set; }
        public DateTime Date { get; }
        public TimeSpan StartTime { get; }
        public TimeSpan EndTime { get; }
        public SlotStatus Status { get; private set; }

        public TimeSlot(DateTime date, TimeSpan startTime, TimeSpan endTime, SlotStatus status = SlotStatus.Available)
        {
            if (endTime <= startTime)
                throw new ArgumentException("The end time must be after the start time.", nameof(endTime));
            if (startTime < TimeSpan.Zero || endTime > TimeSpan.FromHours(24))
                throw new ArgumentOutOfRangeException(nameof(startTime), "Times must fall within a single day.");

            Date = date.Date;
            StartTime = startTime;
            EndTime = endTime;
            Status = status;
        }

        public bool IsAvailable => Status == SlotStatus.Available;

        public TimeSpan Duration => EndTime - StartTime;

        /// <summary>True when both slots are on the same day and their times intersect.</summary>
        public bool Overlaps(TimeSlot other) =>
            other != null && Date == other.Date && StartTime < other.EndTime && other.StartTime < EndTime;

        /// <summary>Reserves the slot. Returns false if it was not available.</summary>
        public bool TryBook()
        {
            if (!IsAvailable) return false;
            Status = SlotStatus.Booked;
            return true;
        }

        /// <summary>Makes a booked slot bookable again (e.g. after the doctor declines the appointment).</summary>
        public void Release()
        {
            if (Status == SlotStatus.Booked) Status = SlotStatus.Available;
        }

        public override string ToString() =>
            $"{Date:yyyy-MM-dd} {StartTime:hh\\:mm}-{EndTime:hh\\:mm}";
    }
}
