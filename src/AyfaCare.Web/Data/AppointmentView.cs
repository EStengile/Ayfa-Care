using System;
using AyfaCare.Core.Formatting;

namespace AyfaCare.Web.Data
{
    /// <summary>Flattened appointment row used by the grids (appointment + slot + doctor + patient).</summary>
    public class AppointmentView
    {
        public int AppointmentId { get; set; }
        public string PatientName { get; set; }
        public string PatientEmail { get; set; }
        public string PatientPhone { get; set; }
        public string DoctorName { get; set; }
        public string Specialisation { get; set; }
        public string Hospital { get; set; }
        public DateTime SlotDate { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public string Reason { get; set; }
        public DateTime BookedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string Status { get; set; }

        public string TimeRange => $"{StartTime:hh\\:mm} - {EndTime:hh\\:mm}";
        public DateTime StartsAt => SlotDate.Date + StartTime;
        public bool IsPending => Status == "Pending";
        public bool IsOpen => Status == "Pending" || Status == "Accepted";
        public bool CanCancel => IsOpen && StartsAt > DateTime.Now;

        public string StatusPillCss => "pill pill-" + (Status ?? "").ToLowerInvariant();

        public string PatientInitials => DisplayText.Initials(PatientName);
        public string PatientAvatarCss => "avatar avatar-c" + DisplayText.AvatarColour(PatientName);

        /// <summary>Short description of the latest change, for "recent activity" lists.</summary>
        public string ActivityText
        {
            get
            {
                switch (Status)
                {
                    case "Accepted": return "Appointment confirmed by Dr. " + DoctorName;
                    case "Declined": return "Dr. " + DoctorName + " could not take your appointment";
                    case "Cancelled": return "Appointment with Dr. " + DoctorName + " cancelled";
                    default: return "Appointment requested with Dr. " + DoctorName;
                }
            }
        }

        public string ActivityIcon
        {
            get
            {
                switch (Status)
                {
                    case "Accepted": return "bi-calendar2-check";
                    case "Declined": return "bi-calendar2-x";
                    case "Cancelled": return "bi-x-circle";
                    default: return "bi-send";
                }
            }
        }
    }
}
