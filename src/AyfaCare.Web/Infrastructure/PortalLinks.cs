using System.Web.SessionState;

namespace AyfaCare.Web.Infrastructure
{
    public static class PortalLinks
    {
        /// <summary>The portal home page for whoever is signed in, or null for a guest.</summary>
        public static string HomeFor(HttpSessionState session)
        {
            if (session[SessionKeys.PatientId] != null) return "~/PatientHome.aspx";
            if (session[SessionKeys.DoctorId] != null) return "~/DoctorHome.aspx";
            if (session[SessionKeys.AdminId] != null) return "~/AdminDashboard.aspx";
            return null;
        }
    }
}
