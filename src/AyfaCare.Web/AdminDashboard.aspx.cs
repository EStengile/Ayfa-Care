using System;
using AyfaCare.Web.Data;
using AyfaCare.Web.Infrastructure;

namespace AyfaCare.Web
{
    public partial class AdminDashboardPage : AdminPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            var appointments = new AppointmentRepository();
            var counts = appointments.Counts();

            litPatients.Text = counts.Patients.ToString("N0");
            litDoctors.Text = new DoctorRepository().Count().ToString("N0");
            litPending.Text = counts.Pending.ToString("N0");
            litAccepted.Text = counts.Accepted.ToString("N0");

            gvRecent.BindWithHeader(appointments.Recent(50));
        }
    }
}
