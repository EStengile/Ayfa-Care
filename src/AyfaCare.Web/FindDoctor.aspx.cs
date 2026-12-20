using System;
using System.Web;
using AyfaCare.Core.Formatting;
using System.Web.UI.WebControls;
using AyfaCare.Core.Models;
using AyfaCare.Web.Data;
using AyfaCare.Web.Infrastructure;

namespace AyfaCare.Web
{
    public partial class FindDoctorPage : BasePage
    {
        protected override bool UsePortalWhenSignedIn => true;

        protected void Page_Load(object sender, EventArgs e)
        {
            var site = Master as SiteMaster;
            if (site != null) site.ActiveSection = "doctors";

            if (IsPostBack) return;

            ddlSpecialisation.Items.Add(new ListItem("All specialisations", ""));
            foreach (string s in Specialisations.All) ddlSpecialisation.Items.Add(new ListItem(s, s));

            string requested = Request.QueryString["specialisation"];
            if (requested != null && ddlSpecialisation.Items.FindByValue(requested) != null)
                ddlSpecialisation.SelectedValue = requested;

            BindDoctors();
        }

        protected void btnSearch_Click(object sender, EventArgs e) => BindDoctors();

        /// <summary>The doctor's photo, or a coloured initials avatar when they have not uploaded one.</summary>
        protected string PhotoHtml(Doctor doctor)
        {
            if (!string.IsNullOrEmpty(doctor.PhotoPath))
                return $"<img class=\"doctor-photo flex-shrink-0\" alt=\"\" src=\"{HttpUtility.HtmlAttributeEncode(ResolveUrl(doctor.PhotoPath))}\" />";

            return $"<span class=\"avatar avatar-lg avatar-c{DisplayText.AvatarColour(doctor.FullName)}\">{HttpUtility.HtmlEncode(DisplayText.Initials(doctor.FullName))}</span>";
        }

        private void BindDoctors()
        {
            var doctors = new DoctorRepository().Search(ddlSpecialisation.SelectedValue, txtSearch.Text);
            rptDoctors.DataSource = doctors;
            rptDoctors.DataBind();
            phNoResults.Visible = doctors.Count == 0;
        }
    }
}
