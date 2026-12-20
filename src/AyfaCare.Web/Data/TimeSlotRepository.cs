using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using AyfaCare.Core.Models;
using AyfaCare.Web.Infrastructure;

namespace AyfaCare.Web.Data
{
    public class TimeSlotRepository
    {
        public List<TimeSlot> ForDoctor(int doctorId, bool upcomingAvailableOnly)
        {
            string sql = @"
SELECT SlotId, DoctorId, SlotDate, StartTime, EndTime, Status
FROM TimeSlots
WHERE DoctorId = @DoctorId" +
                (upcomingAvailableOnly ? " AND Status = 'Available' AND SlotDate >= CAST(GETDATE() AS date)" : "") + @"
ORDER BY SlotDate, StartTime";

            var slots = new List<TimeSlot>();
            using (var con = Db.OpenConnection())
            using (var reader = Db.Command(con, sql).With("@DoctorId", doctorId).ExecuteReader())
            {
                while (reader.Read()) slots.Add(Map(reader));
            }
            return slots;
        }

        public TimeSlot GetById(int slotId)
        {
            using (var con = Db.OpenConnection())
            using (var reader = Db.Command(con,
                           "SELECT SlotId, DoctorId, SlotDate, StartTime, EndTime, Status FROM TimeSlots WHERE SlotId = @SlotId")
                       .With("@SlotId", slotId).ExecuteReader())
            {
                return reader.Read() ? Map(reader) : null;
            }
        }

        /// <summary>
        /// Checks whether the doctor already has a slot that overlaps the given one
        /// (ignoring <paramref name="exceptSlotId"/> when editing).
        /// </summary>
        public bool HasOverlap(int doctorId, TimeSlot slot, int? exceptSlotId = null)
        {
            const string sql = @"
SELECT COUNT(1) FROM TimeSlots
WHERE DoctorId = @DoctorId AND SlotDate = @SlotDate
  AND StartTime < @EndTime AND @StartTime < EndTime
  AND (@ExceptId IS NULL OR SlotId <> @ExceptId)";

            using (var con = Db.OpenConnection())
            {
                return (int)Db.Command(con, sql)
                    .With("@DoctorId", doctorId)
                    .With("@SlotDate", slot.Date)
                    .With("@StartTime", slot.StartTime)
                    .With("@EndTime", slot.EndTime)
                    .With("@ExceptId", exceptSlotId)
                    .ExecuteScalar() > 0;
            }
        }

        public void Add(int doctorId, TimeSlot slot)
        {
            using (var con = Db.OpenConnection())
            {
                Db.Command(con, @"
INSERT INTO TimeSlots (DoctorId, SlotDate, StartTime, EndTime, Status)
VALUES (@DoctorId, @SlotDate, @StartTime, @EndTime, @Status)")
                    .With("@DoctorId", doctorId)
                    .With("@SlotDate", slot.Date)
                    .With("@StartTime", slot.StartTime)
                    .With("@EndTime", slot.EndTime)
                    .With("@Status", slot.Status.ToString())
                    .ExecuteNonQuery();
            }
        }

        /// <summary>Updates a slot. Booked slots and other doctors' slots are never changed.</summary>
        public bool Update(int doctorId, int slotId, TimeSlot slot)
        {
            using (var con = Db.OpenConnection())
            {
                return Db.Command(con, @"
UPDATE TimeSlots
SET SlotDate = @SlotDate, StartTime = @StartTime, EndTime = @EndTime, Status = @Status
WHERE SlotId = @SlotId AND DoctorId = @DoctorId AND Status <> 'Booked'")
                    .With("@SlotId", slotId)
                    .With("@DoctorId", doctorId)
                    .With("@SlotDate", slot.Date)
                    .With("@StartTime", slot.StartTime)
                    .With("@EndTime", slot.EndTime)
                    .With("@Status", slot.Status.ToString())
                    .ExecuteNonQuery() == 1;
            }
        }

        /// <summary>Deletes a slot that belongs to the doctor and has never been booked.</summary>
        public bool Delete(int doctorId, int slotId)
        {
            using (var con = Db.OpenConnection())
            {
                return Db.Command(con, @"
DELETE FROM TimeSlots
WHERE SlotId = @SlotId AND DoctorId = @DoctorId AND Status <> 'Booked'
  AND NOT EXISTS (SELECT 1 FROM Appointments WHERE SlotId = @SlotId)")
                    .With("@SlotId", slotId)
                    .With("@DoctorId", doctorId)
                    .ExecuteNonQuery() == 1;
            }
        }

        private static TimeSlot Map(SqlDataReader r)
        {
            var status = (SlotStatus)Enum.Parse(typeof(SlotStatus), (string)r["Status"]);
            return new TimeSlot((DateTime)r["SlotDate"], (TimeSpan)r["StartTime"], (TimeSpan)r["EndTime"], status)
            {
                Id = (int)r["SlotId"],
                DoctorId = (int)r["DoctorId"]
            };
        }
    }
}
