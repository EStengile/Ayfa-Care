using System;
using System.Collections.Generic;
using System.Text;
using System.Web;
using System.Web.UI;
using AyfaCare.Core.Formatting;
using AyfaCare.Web.Infrastructure;

namespace AyfaCare.Web
{
    /// <summary>Layout for signed-in users: sidebar navigation for the current role plus a top bar.</summary>
    public partial class PortalMaster : MasterPage
    {
        private sealed class NavItem
        {
            public NavItem(string url, string icon, string label) { Url = url; Icon = icon; Label = label; }
            public string Url { get; }
            public string Icon { get; }
            public string Label { get; }
        }

        /// <summary>Optional photo for the top-bar avatar (doctors with a profile picture).</summary>
        public string AvatarImageUrl { get; set; }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            string label, name;
            List<NavItem> items;

            if (Session[SessionKeys.DoctorId] != null)
            {
                label = "Doctor portal";
                name = Session[SessionKeys.DoctorName] as string;
                items = new List<NavItem>
                {
                    new NavItem("~/DoctorHome.aspx", "bi-house", "Overview"),
                    new NavItem("~/DoctorAppointments.aspx", "bi-calendar2-check", "Appointments"),
                    new NavItem("~/DoctorSlots.aspx", "bi-clock", "Availability"),
                    new NavItem("~/DoctorProfile.aspx?id=" + Session[SessionKeys.DoctorId], "bi-person-badge", "My public profile")
                };
            }
            else if (Session[SessionKeys.AdminId] != null)
            {
                label = "Management";
                name = Session[SessionKeys.AdminName] as string;
                items = new List<NavItem>
                {
                    new NavItem("~/AdminDashboard.aspx", "bi-speedometer2", "Dashboard")
                };
            }
            else
            {
                label = "Patient portal";
                name = Session[SessionKeys.PatientName] as string;
                items = new List<NavItem>
                {
                    new NavItem("~/PatientHome.aspx", "bi-house", "Home"),
                    new NavItem("~/FindDoctor.aspx", "bi-search", "Book appointment"),
                    new NavItem("~/MyAppointments.aspx", "bi-calendar3", "My appointments")
                };
            }

            litPortalLabel.Text = label;
            litUserName.Text = name;
            litNav.Text = RenderNav(items);
            litAvatar.Text = RenderAvatar(name);
            litPageTitle.Text = Page.Title;
            Page.Title = string.IsNullOrEmpty(Page.Title) ? "Ayfa Care" : Page.Title + " | Ayfa Care";
        }

        private string RenderNav(IEnumerable<NavItem> items)
        {
            string current = Request.AppRelativeCurrentExecutionFilePath;
            var html = new StringBuilder();
            foreach (var item in items)
            {
                string path = item.Url.Split('?')[0];
                bool active = string.Equals(path, current, StringComparison.OrdinalIgnoreCase);
                html.AppendFormat("<a class=\"nav-link{0}\" href=\"{1}\"{2}><i class=\"bi {3}\"></i>{4}</a>",
                    active ? " active" : "",
                    HttpUtility.HtmlAttributeEncode(ResolveUrl(item.Url)),
                    active ? " aria-current=\"page\"" : "",
                    item.Icon,
                    HttpUtility.HtmlEncode(item.Label));
            }
            return html.ToString();
        }

        private string RenderAvatar(string name)
        {
            if (!string.IsNullOrEmpty(AvatarImageUrl))
                return $"<img class=\"avatar\" style=\"width:44px;height:44px\" src=\"{HttpUtility.HtmlAttributeEncode(ResolveUrl(AvatarImageUrl))}\" alt=\"\" />";

            return $"<span class=\"avatar avatar-c{DisplayText.AvatarColour(name)}\" style=\"width:44px;height:44px\">{HttpUtility.HtmlEncode(DisplayText.Initials(name))}</span>";
        }
    }
}
