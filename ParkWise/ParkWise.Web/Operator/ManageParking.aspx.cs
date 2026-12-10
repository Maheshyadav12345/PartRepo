using System;
using System.Data;
using System.Web;
using System.Web.UI.WebControls;
using ParkWise.BLL;

namespace ParkWise.Web.Operator
{
    public partial class ManageParking : BasePage
    {
        private readonly ReservationService service = new ReservationService();

        protected override string RequiredRole { get { return "Operator"; } }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;
            BindToday();
            string reference = Request.QueryString["ref"];
            if (!string.IsNullOrEmpty(reference)) { txtReference.Text = reference; LoadBooking(reference); }
        }

        private void BindToday()
        {
            gvToday.DataSource = service.GetToday();
            gvToday.DataBind();
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            if (!LoadBooking(txtReference.Text))
                UiHelper.Show(lblMessage, "No booking found with that reference.", false);
        }

        protected void gvToday_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "SelectBooking") return;
            string reference = (string)gvToday.DataKeys[Convert.ToInt32(e.CommandArgument)].Value;
            txtReference.Text = reference;
            LoadBooking(reference);
        }

        /// <summary>Loads the booking from the database and shows only the actions valid for its current status.</summary>
        private bool LoadBooking(string reference)
        {
            lblMessage.Visible = false;
            DataRow r = service.GetDetail(reference);
            if (r == null) { pnlDetail.Visible = false; return false; }

            string status = (string)r["Status"];
            hfReference.Value = (string)r["BookingReference"];
            pnlDetail.Visible = true;

            lblRef.Text = HttpUtility.HtmlEncode((string)r["BookingReference"]);
            lblStatus.Text = HttpUtility.HtmlEncode(status);
            lblCustomer.Text = HttpUtility.HtmlEncode(r["FullName"] + (r["Phone"] is DBNull ? "" : " - " + r["Phone"]));
            lblVehicle.Text = HttpUtility.HtmlEncode(r["VehicleNumber"] + " (" + r["VehicleType"] + ")");
            lblSlot.Text = HttpUtility.HtmlEncode(r["LocationName"] + " / " + r["SlotNumber"] + " (" + r["SlotType"] + ")");
            lblWindow.Text = ((DateTime)r["StartTime"]).ToString("dd MMM yyyy HH:mm") + " - " + ((DateTime)r["EndTime"]).ToString("dd MMM yyyy HH:mm");
            lblRate.Text = "₹" + ((decimal)r["HourlyRate"]).ToString("N2") + " per hour";
            lblCheckIn.Text = r["CheckInTime"] is DBNull ? "-" : ((DateTime)r["CheckInTime"]).ToString("dd MMM yyyy HH:mm");

            pnlCheckIn.Visible = status == "Confirmed";
            pnlCheckOut.Visible = status == "CheckedIn";
            pnlDone.Visible = status == "Completed";
            txtPlate.Text = "";

            if (status == "CheckedIn")
            {
                DateTime checkIn = (DateTime)r["CheckInTime"];
                TimeSpan parked = DateTime.Now - checkIn;
                lblParked.Text = (int)parked.TotalHours + "h " + parked.Minutes + "m";
                lblRunning.Text = "₹" + BillingService.Calculate((decimal)r["HourlyRate"], checkIn, DateTime.Now).ToString("N2");
            }
            if (status == "Completed")
                hlInvoice.NavigateUrl = "~/Invoice.aspx?ref=" + HttpUtility.UrlEncode(hfReference.Value);

            return true;
        }

        protected void btnCheckIn_Click(object sender, EventArgs e)
        {
            ServiceResult result = service.CheckIn(hfReference.Value, txtPlate.Text);
            LoadBooking(hfReference.Value);
            UiHelper.Show(lblMessage, result.Message, result.Success);
            BindToday();
        }

        protected void btnCheckOut_Click(object sender, EventArgs e)
        {
            ServiceResult result = service.CheckOut(hfReference.Value, ddlPayment.SelectedValue);
            LoadBooking(hfReference.Value);
            string message = result.Success
                ? "Vehicle checked out. Final amount: ₹" + ((decimal)result.Data).ToString("N2")
                : result.Message;
            UiHelper.Show(lblMessage, message, result.Success);
            BindToday();
        }
    }
}
