using System;
using AyfaCare.Web.Infrastructure;

namespace AyfaCare.Web
{
    public partial class LogoutPage : BasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("~/", false);
            Context.ApplicationInstance.CompleteRequest();
        }
    }
}
