using System.Data.SqlClient;
using AyfaCare.Core.Models;
using AyfaCare.Core.Security;
using AyfaCare.Web.Infrastructure;

namespace AyfaCare.Web.Data
{
    public class PatientRepository
    {
        public bool EmailExists(string email)
        {
            using (var con = Db.OpenConnection())
            {
                var cmd = Db.Command(con, "SELECT COUNT(1) FROM Patients WHERE Email = @Email").With("@Email", email);
                return (int)cmd.ExecuteScalar() > 0;
            }
        }

        public int Create(Patient patient, string password)
        {
            const string sql = @"
INSERT INTO Patients (FullName, Email, PasswordHash, Phone, DateOfBirth, Gender, Address)
OUTPUT INSERTED.PatientId
VALUES (@FullName, @Email, @PasswordHash, @Phone, @DateOfBirth, @Gender, @Address)";

            using (var con = Db.OpenConnection())
            {
                return (int)Db.Command(con, sql)
                    .With("@FullName", patient.FullName)
                    .With("@Email", patient.Email)
                    .With("@PasswordHash", PasswordHasher.Hash(password))
                    .With("@Phone", patient.Phone)
                    .With("@DateOfBirth", patient.DateOfBirth)
                    .With("@Gender", patient.Gender)
                    .With("@Address", patient.Address)
                    .ExecuteScalar();
            }
        }

        /// <summary>Returns the patient if the email and password match, otherwise null.</summary>
        public Patient Authenticate(string email, string password)
        {
            const string sql = @"
SELECT PatientId, FullName, Email, Phone, Address, DateOfBirth, Gender, CreatedAt, PasswordHash
FROM Patients WHERE Email = @Email";

            using (var con = Db.OpenConnection())
            using (var reader = Db.Command(con, sql).With("@Email", email).ExecuteReader())
            {
                if (!reader.Read() || !PasswordHasher.Verify(password, (string)reader["PasswordHash"]))
                    return null;
                return Map(reader);
            }
        }

        public Patient GetById(int patientId)
        {
            const string sql = @"
SELECT PatientId, FullName, Email, Phone, Address, DateOfBirth, Gender, CreatedAt
FROM Patients WHERE PatientId = @PatientId";

            using (var con = Db.OpenConnection())
            using (var reader = Db.Command(con, sql).With("@PatientId", patientId).ExecuteReader())
            {
                return reader.Read() ? Map(reader) : null;
            }
        }

        private static Patient Map(SqlDataReader r) => new Patient
        {
            Id = (int)r["PatientId"],
            FullName = (string)r["FullName"],
            Email = (string)r["Email"],
            Phone = r.GetStringOrNull("Phone"),
            Address = r.GetStringOrNull("Address"),
            DateOfBirth = r.GetDateOrNull("DateOfBirth"),
            Gender = r.GetStringOrNull("Gender"),
            CreatedAt = (System.DateTime)r["CreatedAt"]
        };
    }
}
