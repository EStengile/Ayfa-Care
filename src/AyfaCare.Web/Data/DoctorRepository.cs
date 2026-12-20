using System.Collections.Generic;
using System.Data.SqlClient;
using AyfaCare.Core.Models;
using AyfaCare.Core.Security;
using AyfaCare.Web.Infrastructure;

namespace AyfaCare.Web.Data
{
    public class DoctorRepository
    {
        private const string Columns =
            "DoctorId, FullName, Email, Phone, Address, LicenceNumber, Specialisation, Hospital, PhotoPath, CreatedAt";

        public bool EmailOrLicenceExists(string email, string licenceNumber)
        {
            using (var con = Db.OpenConnection())
            {
                var cmd = Db.Command(con,
                        "SELECT COUNT(1) FROM Doctors WHERE Email = @Email OR LicenceNumber = @Licence")
                    .With("@Email", email)
                    .With("@Licence", licenceNumber);
                return (int)cmd.ExecuteScalar() > 0;
            }
        }

        public int Create(Doctor doctor, string password)
        {
            const string sql = @"
INSERT INTO Doctors (FullName, Email, PasswordHash, Phone, Address, LicenceNumber, Specialisation, Hospital, PhotoPath)
OUTPUT INSERTED.DoctorId
VALUES (@FullName, @Email, @PasswordHash, @Phone, @Address, @LicenceNumber, @Specialisation, @Hospital, @PhotoPath)";

            using (var con = Db.OpenConnection())
            {
                return (int)Db.Command(con, sql)
                    .With("@FullName", doctor.FullName)
                    .With("@Email", doctor.Email)
                    .With("@PasswordHash", PasswordHasher.Hash(password))
                    .With("@Phone", doctor.Phone)
                    .With("@Address", doctor.Address)
                    .With("@LicenceNumber", doctor.LicenceNumber)
                    .With("@Specialisation", doctor.Specialisation)
                    .With("@Hospital", doctor.Hospital)
                    .With("@PhotoPath", doctor.PhotoPath)
                    .ExecuteScalar();
            }
        }

        public Doctor Authenticate(string email, string password)
        {
            using (var con = Db.OpenConnection())
            using (var reader = Db.Command(con, $"SELECT {Columns}, PasswordHash FROM Doctors WHERE Email = @Email")
                       .With("@Email", email).ExecuteReader())
            {
                if (!reader.Read() || !PasswordHasher.Verify(password, (string)reader["PasswordHash"]))
                    return null;
                return Map(reader);
            }
        }

        public Doctor GetById(int doctorId)
        {
            using (var con = Db.OpenConnection())
            using (var reader = Db.Command(con, $"SELECT {Columns} FROM Doctors WHERE DoctorId = @DoctorId")
                       .With("@DoctorId", doctorId).ExecuteReader())
            {
                return reader.Read() ? Map(reader) : null;
            }
        }

        /// <summary>Doctor directory, optionally filtered by specialisation and a free-text search.</summary>
        public List<Doctor> Search(string specialisation, string text)
        {
            const string sql = @"
SELECT " + Columns + @"
FROM Doctors
WHERE (@Specialisation IS NULL OR Specialisation = @Specialisation)
  AND (@Text IS NULL OR FullName LIKE @Text OR Hospital LIKE @Text OR Address LIKE @Text)
ORDER BY FullName";

            string like = string.IsNullOrWhiteSpace(text) ? null : "%" + EscapeLike(text.Trim()) + "%";

            var doctors = new List<Doctor>();
            using (var con = Db.OpenConnection())
            using (var reader = Db.Command(con, sql)
                       .With("@Specialisation", string.IsNullOrEmpty(specialisation) ? null : specialisation)
                       .With("@Text", like)
                       .ExecuteReader())
            {
                while (reader.Read()) doctors.Add(Map(reader));
            }
            return doctors;
        }

        public int Count()
        {
            using (var con = Db.OpenConnection())
                return (int)Db.Command(con, "SELECT COUNT(1) FROM Doctors").ExecuteScalar();
        }

        // Stops user input such as "50%" being treated as a LIKE wildcard.
        private static string EscapeLike(string value) =>
            value.Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]");

        private static Doctor Map(SqlDataReader r) => new Doctor
        {
            Id = (int)r["DoctorId"],
            FullName = (string)r["FullName"],
            Email = (string)r["Email"],
            Phone = r.GetStringOrNull("Phone"),
            Address = r.GetStringOrNull("Address"),
            LicenceNumber = (string)r["LicenceNumber"],
            Specialisation = (string)r["Specialisation"],
            Hospital = r.GetStringOrNull("Hospital"),
            PhotoPath = r.GetStringOrNull("PhotoPath"),
            CreatedAt = (System.DateTime)r["CreatedAt"]
        };
    }
}
