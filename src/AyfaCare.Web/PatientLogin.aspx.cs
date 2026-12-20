using System;
using AyfaCare.Web.Data;
using AyfaCare.Web.Infrastructure;

namespace AyfaCare.Web
{
    public partial class PatientLoginPage : BasePage
    {
        protected void btnLogin_Click(object sender, EventArgs e)
        {
            var patient = new PatientRepository().Authenticate(txtEmail.Text.Trim(), txtPassword.Text);
            if (patient == null)
            {
                // Same message for unknown email and wrong password, so accounts cannot be enumerated.
                ShowMessage(lblMessage, "Incorrect email or password.", "danger");
                return;
            }

            BeginAuthenticatedSession();
            Session[SessionKeys.PatientId] = patient.Id;
            Session[SessionKeys.PatientName] = patient.FullName;
            RedirectToLocal(Request.QueryString["returnUrl"], "~/PatientHome.aspx");
        }
    }
}
