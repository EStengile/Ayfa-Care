using AyfaCare.Core.Security;
using AyfaCare.Web.Infrastructure;

namespace AyfaCare.Web.Data
{
    public class AdminRepository
    {
        /// <summary>Returns the admin's id if the credentials are valid, otherwise null.</summary>
        public int? Authenticate(string username, string password)
        {
            using (var con = Db.OpenConnection())
            using (var r = Db.Command(con, "SELECT AdminId, PasswordHash FROM Admins WHERE Username = @Username")
                       .With("@Username", username).ExecuteReader())
            {
                if (!r.Read() || !PasswordHasher.Verify(password, (string)r["PasswordHash"])) return null;
                return (int)r["AdminId"];
            }
        }
    }
}
