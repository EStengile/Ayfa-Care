using System;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace AyfaCare.Web.Infrastructure
{
    /// <summary>Common helpers for every page.</summary>
    public abstract class BasePage : Page
    {
        protected int? PatientId => Session[SessionKeys.PatientId] as int?;
        protected int? DoctorId => Session[SessionKeys.DoctorId] as int?;
        protected int? AdminId => Session[SessionKeys.AdminId] as int?;

        /// <summary>
        /// Public pages (doctor directory and profiles) override this so that signed-in users
        /// see them inside their portal layout instead of the public site layout.
        /// </summary>
        protected virtual bool UsePortalWhenSignedIn => false;

        /// <summary>True when the page is being shown inside a portal (sidebar) layout.</summary>
        protected bool InPortal => string.Equals(MasterPageFile, "~/Portal.Master", StringComparison.OrdinalIgnoreCase);

        /// <summary>Wrapper class for page content: public pages need a centred container, portal pages do not.</summary>
        protected string ContentContainerCss => InPortal ? "" : "container-xl py-5";

        protected override void OnPreInit(EventArgs e)
        {
            base.OnPreInit(e);
            if (UsePortalWhenSignedIn && PortalLinks.HomeFor(Session) != null)
                MasterPageFile = "~/Portal.Master";
        }

        /// <summary>Shows a Bootstrap alert in a Label. Text is HTML-encoded.</summary>
        protected static void ShowMessage(Label label, string message, string kind = "info")
        {
            label.Text = HttpUtility.HtmlEncode(message);
            label.CssClass = "alert alert-" + kind + " d-block";
            label.Visible = true;
        }

        /// <summary>Clears any previous sign-in so a user is only ever signed in under one role.</summary>
        protected void BeginAuthenticatedSession()
        {
            Session.Clear();
        }

        /// <summary>
        /// Redirects only to local pages, so a crafted ?returnUrl= cannot send users to another site.
        /// </summary>
        protected void RedirectToLocal(string returnUrl, string fallback)
        {
            bool isLocal = !string.IsNullOrEmpty(returnUrl)
                           && returnUrl.StartsWith("~/", StringComparison.Ordinal)
                           && !returnUrl.Contains("//") && !returnUrl.Contains("\\");
            Response.Redirect(isLocal ? returnUrl : fallback, false);
            Context.ApplicationInstance.CompleteRequest();
        }
    }

    /// <summary>Pages that need a signed-in patient.</summary>
    public abstract class PatientPage : BasePage
    {
        protected int CurrentPatientId => PatientId.Value;

        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);
            if (PatientId == null)
                Response.Redirect("~/PatientLogin.aspx?returnUrl=" +
                                  HttpUtility.UrlEncode(Request.AppRelativeCurrentExecutionFilePath + Request.Url.Query));
        }
    }

    /// <summary>Pages that need a signed-in doctor.</summary>
    public abstract class DoctorPage : BasePage
    {
        protected int CurrentDoctorId => DoctorId.Value;

        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);
            if (DoctorId == null) Response.Redirect("~/DoctorLogin.aspx");
        }
    }

    /// <summary>Pages that need a signed-in administrator.</summary>
    public abstract class AdminPage : BasePage
    {
        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);
            if (AdminId == null) Response.Redirect("~/AdminLogin.aspx");
        }
    }
}
