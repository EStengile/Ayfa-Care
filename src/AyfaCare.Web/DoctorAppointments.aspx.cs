using System;
using System.Web.UI.WebControls;
using AyfaCare.Web.Data;
using AyfaCare.Web.Infrastructure;

namespace AyfaCare.Web
{
    public partial class DoctorAppointmentsPage : DoctorPage
    {
        private readonly AppointmentRepository _appointments = new AppointmentRepository();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) Bind();
        }

        protected void gvAppointments_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "Accept" && e.CommandName != "Decline") return;

            int appointmentId = Convert.ToInt32(e.CommandArgument);
            bool accept = e.CommandName == "Accept";

            if (!_appointments.Respond(appointmentId, CurrentDoctorId, accept))
            {
                ShowMessage(lblMessage, "That appointment has already been handled.", "warning");
                Bind();
                return;
            }

            var appointment = _appointments.GetForDoctor(appointmentId, CurrentDoctorId);
            bool emailed = NotifyPatient(appointment, accept);

            string outcome = accept ? "accepted" : "declined";
            string emailNote = emailed ? " The patient has been emailed." : "";
            ShowMessage(lblMessage, $"Appointment with {appointment.PatientName} {outcome}.{emailNote}", accept ? "success" : "info");
            Bind();
        }

        private static bool NotifyPatient(AppointmentView a, bool accepted)
        {
            string when = $"{a.SlotDate:dddd, d MMMM yyyy} at {a.TimeRange}";
            string body = accepted
                ? $"Dear {a.PatientName},\n\nDr. {a.DoctorName} has accepted your appointment on {when} at {a.Hospital}.\nPlease arrive 10 minutes early.\n\nKind regards,\nAyfaCare"
                : $"Dear {a.PatientName},\n\nUnfortunately Dr. {a.DoctorName} cannot see you on {when}.\nPlease book another time on AyfaCare.\n\nKind regards,\nAyfaCare";

            return EmailService.TrySend(a.PatientEmail, accepted ? "Your appointment is confirmed" : "Your appointment request", body);
        }

        private void Bind() => gvAppointments.BindWithHeader(_appointments.ForDoctor(CurrentDoctorId));
    }
}
