using System;
using AyfaCare.Web.Data;
using AyfaCare.Web.Infrastructure;

namespace AyfaCare.Web
{
    public partial class DoctorProfilePage : BasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            var doctor = int.TryParse(Request.QueryString["id"], out int id) ? new DoctorRepository().GetById(id) : null;
            if (doctor == null)
            {
                phNotFound.Visible = true;
                pnlProfile.Visible = false;
                return;
            }

            Title = doctor.DisplayName;
            imgPhoto.ImageUrl = string.IsNullOrEmpty(doctor.PhotoPath) ? "~/Images/user.png" : doctor.PhotoPath;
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
