using System;

namespace AyfaCare.Core.Models
{
    public class Appointment
    {
        public int Id { get; set; }
        public int SlotId { get; set; }
        public int PatientId { get; set; }
        public string Reason { get; set; }
        public DateTime BookedAt { get; set; }
        public AppointmentStatus Status { get; private set; } = AppointmentStatus.Pending;

        public Appointment() { }

        public Appointment(AppointmentStatus status)
        {
            Status = status;
        }

        public bool IsOpen => Status == AppointmentStatus.Pending || Status == AppointmentStatus.Accepted;

        public void Accept()
        {
            if (Status != AppointmentStatus.Pending)
                throw new InvalidOperationException($"Only pending appointments can be accepted (current status: {Status}).");
            Status = AppointmentStatus.Accepted;
        }

        public void Decline()
        {
            if (Status != AppointmentStatus.Pending)
                throw new InvalidOperationException($"Only pending appointments can be declined (current status: {Status}).");
            Status = AppointmentStatus.Declined;
        }

        public void Cancel()
        {
            if (!IsOpen)
                throw new InvalidOperationException($"This appointment is already {Status.ToString().ToLowerInvariant()}.");
            Status = AppointmentStatus.Cancelled;
        }
    }
}
