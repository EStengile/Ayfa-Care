using System;
using System.Web.UI.WebControls;
using AyfaCare.Web.Data;
using AyfaCare.Web.Infrastructure;

namespace AyfaCare.Web
{
    public partial class MyAppointmentsPage : PatientPage
    {
        private readonly AppointmentRepository _appointments = new AppointmentRepository();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            if (Request.QueryString["booked"] == "1")
                ShowMessage(lblMessage, "Your appointment request has been sent. The doctor will accept or decline it shortly.", "success");

            Bind();
        }

        protected void gvAppointments_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "CancelAppointment") return;

            bool cancelled = _appointments.CancelByPatient(Convert.ToInt32(e.CommandArgument), CurrentPatientId);
            if (cancelled)
                ShowMessage(lblMessage, "Your appointment has been cancelled.", "info");
            else
                ShowMessage(lblMessage, "That appointment can no longer be cancelled.", "warning");

            Bind();
        }

        private void Bind() => gvAppointments.BindWithHeader(_appointments.ForPatient(CurrentPatientId));
    }
}
