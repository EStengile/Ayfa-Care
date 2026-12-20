using System;
using System.Globalization;
using System.Web.UI.WebControls;
using AyfaCare.Core.Models;
using AyfaCare.Web.Data;
using AyfaCare.Web.Infrastructure;

namespace AyfaCare.Web
{
    public partial class DoctorSlotsPage : DoctorPage
    {
        private readonly TimeSlotRepository _slots = new TimeSlotRepository();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            if (Request.QueryString["welcome"] == "1")
                ShowMessage(lblMessage, "Welcome to AyfaCare! Add the times you are available so patients can book you.", "success");

            ResetForm();
            BindSlots();
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            TimeSlot slot = ReadForm(out string error);
            if (slot == null)
            {
                ShowMessage(lblMessage, error, "danger");
                return;
            }

            int? editingId = int.TryParse(hfSlotId.Value, out int id) ? id : (int?)null;

            if (_slots.HasOverlap(CurrentDoctorId, slot, editingId))
            {
                ShowMessage(lblMessage, "This slot overlaps one of your existing slots.", "danger");
                return;
            }

            if (editingId == null)
            {
                _slots.Add(CurrentDoctorId, slot);
                ShowMessage(lblMessage, $"Added {slot}.", "success");
            }
            else if (_slots.Update(CurrentDoctorId, editingId.Value, slot))
            {
                ShowMessage(lblMessage, $"Updated slot to {slot}.", "success");
            }
            else
            {
                ShowMessage(lblMessage, "That slot could not be updated because it has already been booked.", "warning");
            }

            ResetForm();
            BindSlots();
        }

        protected void btnClear_Click(object sender, EventArgs e) => ResetForm();

        protected void gvSlots_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int slotId = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "EditSlot")
            {
                var slot = _slots.GetById(slotId);
                if (slot == null || slot.DoctorId != CurrentDoctorId) return;

                hfSlotId.Value = slot.Id.ToString(CultureInfo.InvariantCulture);
                txtDate.Text = slot.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                txtStart.Text = slot.StartTime.ToString(@"hh\:mm", CultureInfo.InvariantCulture);
                txtEnd.Text = slot.EndTime.ToString(@"hh\:mm", CultureInfo.InvariantCulture);
                ddlStatus.SelectedValue = slot.Status == SlotStatus.Unavailable ? "Unavailable" : "Available";
                litFormTitle.Text = "Edit time slot";
                btnSave.Text = "Save changes";
            }
            else if (e.CommandName == "DeleteSlot")
            {
                if (_slots.Delete(CurrentDoctorId, slotId))
                    ShowMessage(lblMessage, "Time slot deleted.", "info");
                else
                    ShowMessage(lblMessage, "Slots that have appointments cannot be deleted. Decline the appointment first.", "warning");

                ResetForm();
                BindSlots();
            }
        }

        private TimeSlot ReadForm(out string error)
        {
            error = null;
            bool okDate = DateTime.TryParseExact(txtDate.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date);
            bool okStart = TimeSpan.TryParseExact(txtStart.Text, @"hh\:mm", CultureInfo.InvariantCulture, out TimeSpan start);
            bool okEnd = TimeSpan.TryParseExact(txtEnd.Text, @"hh\:mm", CultureInfo.InvariantCulture, out TimeSpan end);

            if (!okDate || !okStart || !okEnd) { error = "Please enter a date, start time and end time."; return null; }
            if (date < DateTime.Today) { error = "Time slots cannot be in the past."; return null; }
            if (end <= start) { error = "The end time must be after the start time."; return null; }

            var status = ddlStatus.SelectedValue == "Unavailable" ? SlotStatus.Unavailable : SlotStatus.Available;
            return new TimeSlot(date, start, end, status);
        }

        private void ResetForm()
        {
            hfSlotId.Value = "";
            txtDate.Text = DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            txtStart.Text = "";
            txtEnd.Text = "";
            ddlStatus.SelectedValue = "Available";
            litFormTitle.Text = "Add a time slot";
            btnSave.Text = "Add slot";
        }

        private void BindSlots() => gvSlots.BindWithHeader(_slots.ForDoctor(CurrentDoctorId, upcomingAvailableOnly: false));
    }
}
