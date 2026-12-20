using System;
using System.Linq;
using AyfaCare.Core.Formatting;
using AyfaCare.Web.Data;
using AyfaCare.Web.Infrastructure;

namespace AyfaCare.Web
{
    public partial class DoctorHomePage : DoctorPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            var doctor = new DoctorRepository().GetById(CurrentDoctorId);
            if (!string.IsNullOrEmpty(doctor?.PhotoPath))
                ((PortalMaster)Master).AvatarImageUrl = doctor.PhotoPath;

            DateTime now = DateTime.Now;
            litGreeting.Text = $"{DisplayText.Greeting(now)}, Dr {DisplayText.LastName(doctor?.FullName)}";
            litDate.Text = now.ToString("dddd, d MMMM yyyy");

            var appointments = new AppointmentRepository().ForDoctor(CurrentDoctorId);
            var upcoming = appointments
                .Where(a => a.IsOpen && a.StartsAt >= now.AddHours(-1))
                .OrderBy(a => a.StartsAt)
                .ToList();
            var pending = appointments.Where(a => a.IsPending && a.StartsAt > now).OrderBy(a => a.StartsAt).ToList();

            litToday.Text = upcoming.Count(a => a.SlotDate.Date == now.Date).ToString();
            litPending.Text = pending.Count.ToString();
            litOpenSlots.Text = new TimeSlotRepository().ForDoctor(CurrentDoctorId, upcomingAvailableOnly: true).Count.ToString();

            gvSchedule.BindWithHeader(upcoming.Take(6).ToList());
            gvPending.BindWithHeader(pending.Take(5).ToList());

            var next = upcoming.FirstOrDefault();
            if (next == null)
            {
                phNext.Visible = false;
                phNoNext.Visible = true;
                return;
            }

            litNextInitials.Text = next.PatientInitials;
            litNextName.Text = next.PatientName;
            litNextWhen.Text = $"{DayLabel(next.SlotDate)} {next.StartTime:hh\\:mm}";
            litNextReason.Text = next.Reason;
            lnkEmail.NavigateUrl = "mailto:" + next.PatientEmail;
        }

        /// <summary>"Today", "Tomorrow" or a short date such as "Tue 23 Dec".</summary>
        protected string DayLabel(DateTime date)
        {
            int days = (date.Date - DateTime.Today).Days;
            if (days == 0) return "Today";
            if (days == 1) return "Tomorrow";
            return date.ToString("ddd d MMM");
        }
    }
}
