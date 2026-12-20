using System;
using System.Web;
using AyfaCare.Core.Formatting;
using AyfaCare.Web.Data;
using AyfaCare.Web.Infrastructure;

namespace AyfaCare.Web
{
    public partial class DoctorProfilePage : BasePage
    {
        protected override bool UsePortalWhenSignedIn => true;

        protected void Page_Load(object sender, EventArgs e)
        {
            var site = Master as SiteMaster;
            if (site != null) site.ActiveSection = "doctors";

            if (IsPostBack) return;

            var doctor = int.TryParse(Request.QueryString["id"], out int id) ? new DoctorRepository().GetById(id) : null;
            if (doctor == null)
            {
                phNotFound.Visible = true;
                pnlProfile.Visible = false;
                return;
            }

            Title = doctor.DisplayName;
            litPhoto.Text = string.IsNullOrEmpty(doctor.PhotoPath)
                ? $"<span class=\"avatar avatar-lg avatar-c{DisplayText.AvatarColour(doctor.FullName)}\" style=\"width:150px;height:150px;font-size:3rem\">{HttpUtility.HtmlEncode(DisplayText.Initials(doctor.FullName))}</span>"
                : $"<img class=\"doctor-photo-lg\" alt=\"\" src=\"{HttpUtility.HtmlAttributeEncode(ResolveUrl(doctor.PhotoPath))}\" />";
            litName.Text = doctor.DisplayName;
            litSpecialisation.Text = doctor.Specialisation;
            litHospital.Text = doctor.Hospital;
            litAddress.Text = doctor.Address;
            litPhone.Text = doctor.Phone;
            litEmail.Text = doctor.Email;

            gvSlots.DataSource = new TimeSlotRepository().ForDoctor(doctor.Id, upcomingAvailableOnly: true);
            gvSlots.DataBind();
        }
    }
}
