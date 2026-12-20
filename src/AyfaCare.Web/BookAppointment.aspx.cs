using System;
using AyfaCare.Core.Models;
using AyfaCare.Web.Data;
using AyfaCare.Web.Infrastructure;

namespace AyfaCare.Web
{
    public partial class BookAppointmentPage : PatientPage
    {
        private TimeSlot _slot;

        protected void Page_Load(object sender, EventArgs e)
        {
            _slot = int.TryParse(Request.QueryString["slot"], out int slotId) ? new TimeSlotRepository().GetById(slotId) : null;
            if (_slot == null || !_slot.IsAvailable || _slot.Date < DateTime.Today)
            {
                pnlBooking.Visible = false;
                ShowMessage(lblMessage, "Sorry, that time slot is no longer available. Please choose another one.", "warning");
                return;
            }

            if (IsPostBack) return;

            var doctor = new DoctorRepository().GetById(_slot.DoctorId);
            var patient = new PatientRepository().GetById(CurrentPatientId);

            litDoctor.Text = $"{doctor.DisplayName} ({doctor.Specialisation})";
            litLocation.Text = $"{doctor.Hospital}, {doctor.Address}";
            litWhen.Text = $"{_slot.Date:dddd, d MMMM yyyy} at {_slot.StartTime:hh\\:mm} - {_slot.EndTime:hh\\:mm}";
            litPatient.Text = $"{patient.FullName} ({patient.Email})";
            lnkBack.NavigateUrl = "~/DoctorProfile.aspx?id=" + doctor.Id;
        }

        protected void btnConfirm_Click(object sender, EventArgs e)
        {
            if (!pnlBooking.Visible) return; // slot became unavailable during Page_Load

            string reason = txtReason.Text.Trim();
            if (reason.Length == 0)
            {
                ShowMessage(lblMessage, "Please tell the doctor the reason for your visit.", "danger");
                return;
            }
            if (reason.Length > 500) reason = reason.Substring(0, 500);

            var result = new AppointmentRepository().Book(_slot.Id, CurrentPatientId, reason);
            if (result == BookingResult.SlotUnavailable)
            {
                pnlBooking.Visible = false;
                ShowMessage(lblMessage, "Someone else has just booked this slot. Please choose another time.", "warning");
                return;
            }

            Response.Redirect("~/MyAppointments.aspx?booked=1", false);
            Context.ApplicationInstance.CompleteRequest();
        }
    }
}
