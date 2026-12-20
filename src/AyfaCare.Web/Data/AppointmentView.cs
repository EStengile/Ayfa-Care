using System;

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
        public string Status { get; set; }

        public string TimeRange => $"{StartTime:hh\\:mm} - {EndTime:hh\\:mm}";
        public bool IsPending => Status == "Pending";
        public bool CanCancel => (Status == "Pending" || Status == "Accepted") && SlotDate >= DateTime.Today;

        public string StatusBadgeCss
        {
            get
            {
                switch (Status)
                {
                    case "Accepted": return "badge bg-success";
                    case "Declined": return "badge bg-danger";
                    case "Cancelled": return "badge bg-secondary";
                    default: return "badge bg-warning text-dark";
                }
            }
        }
    }
}
