using System;
using System.Collections.Generic;
using System.Globalization;
using AyfaCare.Core.Models;
using AyfaCare.Core.Validation;
using AyfaCare.Web.Data;
using AyfaCare.Web.Infrastructure;

namespace AyfaCare.Web
{
    public partial class PatientRegisterPage : BasePage
    {
        private readonly PatientRepository _patients = new PatientRepository();

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(txtFullName.Text)) errors.Add("Please enter your full name.");
            if (!InputValidator.IsValidEmail(email)) errors.Add("Please enter a valid email address.");
            if (!InputValidator.IsValidPhone(txtPhone.Text)) errors.Add("Please enter a valid South African phone number.");

            bool hasDob = DateTime.TryParseExact(txtDateOfBirth.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out DateTime dob);
            if (!hasDob || !InputValidator.IsValidDateOfBirth(dob, DateTime.Today))
                errors.Add("Please enter a valid date of birth.");

            var passwordProblems = InputValidator.PasswordProblems(txtPassword.Text);
            if (passwordProblems.Count > 0)
                errors.Add("Your password must " + string.Join(", ", passwordProblems) + ".");
            if (txtPassword.Text != txtConfirmPassword.Text) errors.Add("The passwords do not match.");

            if (errors.Count == 0 && _patients.EmailExists(email))
                errors.Add("An account with this email already exists. Try signing in instead.");

            if (errors.Count > 0)
            {
                ShowMessage(lblMessage, string.Join(" ", errors), "danger");
                return;
            }

            var patient = new Patient
            {
                FullName = txtFullName.Text.Trim(),
                Email = email,
                Phone = txtPhone.Text.Trim(),
                DateOfBirth = dob,
                Gender = string.IsNullOrEmpty(ddlGender.SelectedValue) ? null : ddlGender.SelectedValue,
                Address = txtAddress.Text.Trim()
            };
            patient.Id = _patients.Create(patient, txtPassword.Text);

            BeginAuthenticatedSession();
            Session[SessionKeys.PatientId] = patient.Id;
            Session[SessionKeys.PatientName] = patient.FullName;
            Response.Redirect("~/PatientHome.aspx?welcome=1", false);
            Context.ApplicationInstance.CompleteRequest();
        }
    }
}
