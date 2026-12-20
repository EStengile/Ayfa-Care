using System;
using AyfaCare.Web.Data;
using AyfaCare.Web.Infrastructure;

namespace AyfaCare.Web
{
    public partial class DoctorLoginPage : BasePage
    {
        protected void btnLogin_Click(object sender, EventArgs e)
        {
            var doctor = new DoctorRepository().Authenticate(txtEmail.Text.Trim(), txtPassword.Text);
            if (doctor == null)
            {
                ShowMessage(lblMessage, "Incorrect email or password.", "danger");
                return;
            }

            BeginAuthenticatedSession();
            Session[SessionKeys.DoctorId] = doctor.Id;
            Session[SessionKeys.DoctorName] = doctor.DisplayName;
            Response.Redirect("~/DoctorAppointments.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }
    }
}
