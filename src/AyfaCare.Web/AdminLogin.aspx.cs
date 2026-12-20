using System;
using AyfaCare.Web.Data;
using AyfaCare.Web.Infrastructure;

namespace AyfaCare.Web
{
    public partial class AdminLoginPage : BasePage
    {
        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            int? adminId = new AdminRepository().Authenticate(username, txtPassword.Text);
            if (adminId == null)
            {
                ShowMessage(lblMessage, "Incorrect username or password.", "danger");
                return;
            }

            BeginAuthenticatedSession();
            Session[SessionKeys.AdminId] = adminId.Value;
            Session[SessionKeys.AdminName] = username;
            Response.Redirect("~/AdminDashboard.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }
    }
}
