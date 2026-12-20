using System;
using System.Web.UI;
using AyfaCare.Web.Infrastructure;

namespace AyfaCare.Web
{
    public partial class SiteMaster : MasterPage
    {
        /// <summary>Which top-nav item to highlight: "home" or "doctors".</summary>
        public string ActiveSection { get; set; }

        protected string ActiveClass(string section) => section == ActiveSection ? "active" : "";

        protected void Page_PreRender(object sender, EventArgs e)
        {
            string portal = PortalLinks.HomeFor(Session);
            phGuest.Visible = portal == null;
            phSignedIn.Visible = portal != null;
            lnkPortal.NavigateUrl = portal;

            Page.Title = string.IsNullOrEmpty(Page.Title) ? "Ayfa Care" : Page.Title + " | Ayfa Care";
        }
    }
}
