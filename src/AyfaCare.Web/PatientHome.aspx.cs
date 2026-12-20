using System;
using System.Linq;
using AyfaCare.Core.Formatting;
using AyfaCare.Web.Data;
using AyfaCare.Web.Infrastructure;

namespace AyfaCare.Web
{
    public partial class PatientHomePage : PatientPage
    {
        protected AppointmentView NextAppointment { get; private set; }

        // Exposed as a plain property because .aspx markup is compiled with the C# 5 compiler built into .NET Framework.
        protected string NextPillCss => NextAppointment == null ? "" : NextAppointment.StatusPillCss;

        protected void Page_Load(object sender, EventArgs e)
        {
            string firstName = DisplayText.FirstName(Session[SessionKeys.PatientName] as string);
            litWelcome.Text = Request.QueryString["welcome"] == "1"
                ? $"Welcome to Ayfa Care, {firstName}"
                : $"Welcome back, {firstName}";

            var appointments = new AppointmentRepository().ForPatient(CurrentPatientId);

            NextAppointment = appointments
                .Where(a => a.IsOpen && a.StartsAt > DateTime.Now)
                .OrderBy(a => a.StartsAt)
                .FirstOrDefault();

            if (NextAppointment == null)
            {
                phNext.Visible = false;
                phNoNext.Visible = true;
            }
            else
            {
                litNextStatus.Text = NextAppointment.Status == "Accepted" ? "Confirmed" : "Awaiting doctor";
                litNextService.Text = NextAppointment.Specialisation;
                litNextDoctor.Text = "Dr. " + NextAppointment.DoctorName;
                litNextWhen.Text = $"{NextAppointment.SlotDate:d MMMM yyyy} \u00b7 {NextAppointment.StartTime:hh\\:mm}";
                litNextWhere.Text = NextAppointment.Hospital;
            }

            var recent = appointments.OrderByDescending(a => a.UpdatedAt).Take(5).ToList();
            rptActivity.DataSource = recent;
            rptActivity.DataBind();
            phNoActivity.Visible = recent.Count == 0;
        }

        protected string RelativeTime(DateTime when) => DisplayText.RelativeDateTime(when, DateTime.Now);
    }
}
