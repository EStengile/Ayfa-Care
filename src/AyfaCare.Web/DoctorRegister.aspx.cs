using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;
using AyfaCare.Core.Models;
using AyfaCare.Core.Validation;
using AyfaCare.Web.Data;
using AyfaCare.Web.Infrastructure;

namespace AyfaCare.Web
{
    public partial class DoctorRegisterPage : BasePage
    {
        private readonly DoctorRepository _doctors = new DoctorRepository();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;
            foreach (string s in Specialisations.All) ddlSpecialisation.Items.Add(new ListItem(s, s));
        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string licence = txtLicence.Text.Trim();
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(txtFullName.Text)) errors.Add("Please enter your full name.");
            if (!InputValidator.IsValidEmail(email)) errors.Add("Please enter a valid email address.");
            if (!InputValidator.IsValidPhone(txtPhone.Text)) errors.Add("Please enter a valid South African phone number.");
            if (licence.Length == 0) errors.Add("Please enter your practice licence number.");
            if (string.IsNullOrWhiteSpace(txtHospital.Text)) errors.Add("Please enter your hospital or practice name.");
            if (string.IsNullOrWhiteSpace(txtAddress.Text)) errors.Add("Please enter your practice address.");
            if (!Specialisations.All.Contains(ddlSpecialisation.SelectedValue)) errors.Add("Please choose a specialisation.");

            var passwordProblems = InputValidator.PasswordProblems(txtPassword.Text);
            if (passwordProblems.Count > 0)
                errors.Add("Your password must " + string.Join(", ", passwordProblems) + ".");
            if (txtPassword.Text != txtConfirmPassword.Text) errors.Add("The passwords do not match.");

            string photoError = fuPhoto.HasFile ? PhotoStorage.Validate(fuPhoto.PostedFile) : null;
            if (photoError != null) errors.Add(photoError);

            if (errors.Count == 0 && _doctors.EmailOrLicenceExists(email, licence))
                errors.Add("A doctor with this email or licence number is already registered.");

            if (errors.Count > 0)
            {
                ShowMessage(lblMessage, string.Join(" ", errors), "danger");
                return;
            }

            var doctor = new Doctor
            {
                FullName = txtFullName.Text.Trim(),
                Email = email,
                Phone = txtPhone.Text.Trim(),
                LicenceNumber = licence,
                Specialisation = ddlSpecialisation.SelectedValue,
                Hospital = txtHospital.Text.Trim(),
                Address = txtAddress.Text.Trim(),
                PhotoPath = fuPhoto.HasFile ? PhotoStorage.Save(fuPhoto.PostedFile, Server) : null
            };
            doctor.Id = _doctors.Create(doctor, txtPassword.Text);

            BeginAuthenticatedSession();
            Session[SessionKeys.DoctorId] = doctor.Id;
            Session[SessionKeys.DoctorName] = doctor.DisplayName;
            Response.Redirect("~/DoctorSlots.aspx?welcome=1", false);
            Context.ApplicationInstance.CompleteRequest();
        }
    }
}
