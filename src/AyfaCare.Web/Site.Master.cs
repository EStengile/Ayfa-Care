using System;
using System.Web.UI;
using AyfaCare.Web.Infrastructure;

namespace AyfaCare.Web
{
    public partial class SiteMaster : MasterPage
    {
        protected void Page_PreRender(object sender, EventArgs e)
        {
            bool isPatient = Session[SessionKeys.PatientId] != null;
            bool isDoctor = Session[SessionKeys.DoctorId] != null;
            bool isAdmin = Session[SessionKeys.AdminId] != null;

            phGuest.Visible = !isPatient && !isDoctor && !isAdmin;
            phPatient.Visible = isPatient;
            phDoctor.Visible = isDoctor;
            phAdmin.Visible = isAdmin;
            phSignOut.Visible = isPatient || isDoctor || isAdmin;

            litPatientName.Text = Session[SessionKeys.PatientName] as string;
            litDoctorName.Text = Session[SessionKeys.DoctorName] as string;

            Page.Title = string.IsNullOrEmpty(Page.Title) ? "AyfaCare" : Page.Title + " | AyfaCare";
        }
    }
}
