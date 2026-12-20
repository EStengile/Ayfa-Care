using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using AyfaCare.Core.Models;
using AyfaCare.Web.Infrastructure;

namespace AyfaCare.Web.Data
{
    public enum BookingResult
    {
        Booked,
        SlotUnavailable
    }

    public class AppointmentRepository
    {
        private const string ViewSql = @"
SELECT a.AppointmentId, a.Reason, a.BookedAt, a.Status, a.UpdatedAt,
       p.FullName AS PatientName, p.Email AS PatientEmail, p.Phone AS PatientPhone,
       d.FullName AS DoctorName, d.Specialisation, d.Hospital,
       s.SlotDate, s.StartTime, s.EndTime
FROM Appointments a
JOIN TimeSlots s ON s.SlotId = a.SlotId
JOIN Doctors d   ON d.DoctorId = s.DoctorId
JOIN Patients p  ON p.PatientId = a.PatientId";

        /// <summary>
        /// Books a slot for a patient. The slot is claimed with a conditional UPDATE inside a
        /// transaction, so two patients can never book the same slot.
        /// </summary>
        public BookingResult Book(int slotId, int patientId, string reason)
        {
            using (var con = Db.OpenConnection())
            using (var tx = con.BeginTransaction())
            {
                int claimed = Db.Command(con,
                        "UPDATE TimeSlots SET Status = 'Booked' WHERE SlotId = @SlotId AND Status = 'Available' AND SlotDate >= CAST(GETDATE() AS date)", tx)
                    .With("@SlotId", slotId)
                    .ExecuteNonQuery();

                if (claimed != 1)
                {
                    tx.Rollback();
                    return BookingResult.SlotUnavailable;
                }

                Db.Command(con, @"
INSERT INTO Appointments (SlotId, PatientId, Reason, Status)
VALUES (@SlotId, @PatientId, @Reason, 'Pending')", tx)
                    .With("@SlotId", slotId)
                    .With("@PatientId", patientId)
                    .With("@Reason", reason)
                    .ExecuteNonQuery();

                tx.Commit();
                return BookingResult.Booked;
            }
        }

        public List<AppointmentView> ForDoctor(int doctorId) =>
            Query(ViewSql + " WHERE s.DoctorId = @Id ORDER BY s.SlotDate DESC, s.StartTime", doctorId);

        public List<AppointmentView> ForPatient(int patientId) =>
            Query(ViewSql + " WHERE a.PatientId = @Id ORDER BY s.SlotDate DESC, s.StartTime", patientId);

        public List<AppointmentView> Recent(int count) =>
            Query("SELECT TOP (@Id) * FROM (" + ViewSql + ") x ORDER BY BookedAt DESC", count);

        public AppointmentView GetForDoctor(int appointmentId, int doctorId)
        {
            var rows = Query(ViewSql + " WHERE a.AppointmentId = @Id AND s.DoctorId = @DoctorId", appointmentId,
                cmd => cmd.With("@DoctorId", doctorId));
            return rows.Count == 1 ? rows[0] : null;
        }

        /// <summary>
        /// Lets a doctor accept or decline one of their own pending appointments.
        /// Declining releases the slot so another patient can book it.
        /// </summary>
        public bool Respond(int appointmentId, int doctorId, bool accept)
        {
            var current = GetForDoctor(appointmentId, doctorId);
            if (current == null) return false;

            var appointment = new Appointment(Parse(current.Status));
            try
            {
                if (accept) appointment.Accept(); else appointment.Decline();
            }
            catch (InvalidOperationException)
            {
                return false;
            }

            return ChangeStatus(appointmentId, appointment.Status, releaseSlot: !accept);
        }

        /// <summary>Lets a patient cancel one of their own open appointments; the slot is released.</summary>
        public bool CancelByPatient(int appointmentId, int patientId)
        {
            string status;
            using (var con = Db.OpenConnection())
            {
                status = Db.Command(con,
                        "SELECT Status FROM Appointments WHERE AppointmentId = @Id AND PatientId = @PatientId")
                    .With("@Id", appointmentId)
                    .With("@PatientId", patientId)
                    .ExecuteScalar() as string;
            }
            if (status == null) return false;

            var appointment = new Appointment(Parse(status));
            try
            {
                appointment.Cancel();
            }
            catch (InvalidOperationException)
            {
                return false;
            }

            return ChangeStatus(appointmentId, appointment.Status, releaseSlot: true);
        }

        public (int Patients, int Pending, int Accepted, int Total) Counts()
        {
            const string sql = @"
SELECT (SELECT COUNT(1) FROM Patients),
       SUM(CASE WHEN Status = 'Pending' THEN 1 ELSE 0 END),
       SUM(CASE WHEN Status = 'Accepted' THEN 1 ELSE 0 END),
       COUNT(1)
FROM Appointments";

            using (var con = Db.OpenConnection())
            using (var r = Db.Command(con, sql).ExecuteReader())
            {
                r.Read();
                int Value(int i) => r.IsDBNull(i) ? 0 : r.GetInt32(i);
                return (Value(0), Value(1), Value(2), Value(3));
            }
        }

        private static bool ChangeStatus(int appointmentId, AppointmentStatus newStatus, bool releaseSlot)
        {
            using (var con = Db.OpenConnection())
            using (var tx = con.BeginTransaction())
            {
                int updated = Db.Command(con,
                        "UPDATE Appointments SET Status = @Status, UpdatedAt = SYSDATETIME() WHERE AppointmentId = @Id", tx)
                    .With("@Status", newStatus.ToString())
                    .With("@Id", appointmentId)
                    .ExecuteNonQuery();

                if (releaseSlot)
                {
                    Db.Command(con, @"
UPDATE TimeSlots SET Status = 'Available'
WHERE Status = 'Booked' AND SlotId = (SELECT SlotId FROM Appointments WHERE AppointmentId = @Id)", tx)
                        .With("@Id", appointmentId)
                        .ExecuteNonQuery();
                }

                tx.Commit();
                return updated == 1;
            }
        }

        private static AppointmentStatus Parse(string status) =>
            (AppointmentStatus)Enum.Parse(typeof(AppointmentStatus), status);

        private static List<AppointmentView> Query(string sql, int id, Action<SqlCommand> extra = null)
        {
            var rows = new List<AppointmentView>();
            using (var con = Db.OpenConnection())
            {
                var cmd = Db.Command(con, sql).With("@Id", id);
                extra?.Invoke(cmd);
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        rows.Add(new AppointmentView
                        {
                            AppointmentId = (int)r["AppointmentId"],
                            PatientName = (string)r["PatientName"],
                            PatientEmail = (string)r["PatientEmail"],
                            PatientPhone = r.GetStringOrNull("PatientPhone"),
                            DoctorName = (string)r["DoctorName"],
                            Specialisation = (string)r["Specialisation"],
                            Hospital = r.GetStringOrNull("Hospital"),
                            SlotDate = (DateTime)r["SlotDate"],
                            StartTime = (TimeSpan)r["StartTime"],
                            EndTime = (TimeSpan)r["EndTime"],
                            Reason = r.GetStringOrNull("Reason"),
                            BookedAt = (DateTime)r["BookedAt"],
                            Status = (string)r["Status"],
                            UpdatedAt = (DateTime)r["UpdatedAt"]
                        });
                    }
                }
            }
            return rows;
        }
    }
}
