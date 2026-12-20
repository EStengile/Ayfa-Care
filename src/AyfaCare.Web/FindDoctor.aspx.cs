using System;
using System.Web.UI.WebControls;
using AyfaCare.Core.Models;
using AyfaCare.Web.Data;
using AyfaCare.Web.Infrastructure;

namespace AyfaCare.Web
{
    public partial class FindDoctorPage : BasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            ddlSpecialisation.Items.Add(new ListItem("All specialisations", ""));
            foreach (string s in Specialisations.All) ddlSpecialisation.Items.Add(new ListItem(s, s));

            if (Request.QueryString["welcome"] == "1")
                ShowMessage(lblMessage, "Welcome to AyfaCare! Choose a doctor to book your first appointment.", "success");

            BindDoctors();
        }

        protected void btnSearch_Click(object sender, EventArgs e) => BindDoctors();

        private void BindDoctors()
        {
            var doctors = new DoctorRepository().Search(ddlSpecialisation.SelectedValue, txtSearch.Text);
            rptDoctors.DataSource = doctors;
            rptDoctors.DataBind();
            phNoResults.Visible = doctors.Count == 0;
        }
    }
}
