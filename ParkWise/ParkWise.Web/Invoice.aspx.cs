using System;
using System.Data;
using System.Web;
using ParkWise.BLL;

namespace ParkWise.Web
{
    // Available to any signed-in role, but customers can only open their own invoices.
    public partial class Invoice : BasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            DataRow r = new ReservationService().GetDetail(Request.QueryString["ref"]);
            if (r == null || (CurrentRole == "Customer" && (int)r["UserId"] != CurrentUserId))
            {
                UiHelper.Show(lblMessage, "Invoice not found.", false);
                return;
            }
            if ((string)r["Status"] != "Completed" || r["CheckInTime"] is DBNull || r["CheckOutTime"] is DBNull)
            {
                UiHelper.Show(lblMessage, "The invoice is available after the vehicle has checked out.", false);
                return;
            }

            DateTime checkIn = (DateTime)r["CheckInTime"], checkOut = (DateTime)r["CheckOutTime"];
            pnlInvoice.Visible = true;

            lblRef.Text = HttpUtility.HtmlEncode((string)r["BookingReference"]);
            lblIssued.Text = checkOut.ToString("dd MMM yyyy HH:mm");
            lblCustomer.Text = HttpUtility.HtmlEncode((string)r["FullName"]);
            lblVehicle.Text = HttpUtility.HtmlEncode(r["VehicleNumber"] + " (" + r["VehicleType"] + ")");
            lblLocation.Text = HttpUtility.HtmlEncode(r["LocationName"] + ", " + r["Address"]);
            lblSlot.Text = HttpUtility.HtmlEncode(r["SlotNumber"] + " (" + r["SlotType"] + ")");
            lblWindow.Text = ((DateTime)r["StartTime"]).ToString("dd MMM yyyy HH:mm") + " - " + ((DateTime)r["EndTime"]).ToString("dd MMM yyyy HH:mm");
            lblIn.Text = checkIn.ToString("dd MMM yyyy HH:mm");
            lblOut.Text = checkOut.ToString("dd MMM yyyy HH:mm");
            lblRate.Text = "₹" + ((decimal)r["HourlyRate"]).ToString("N2");
            lblHours.Text = BillingService.BillableHours(checkIn, checkOut).ToString();
            lblTotal.Text = "₹" + ((decimal)r["FinalAmount"]).ToString("N2");
            lblPayment.Text = HttpUtility.HtmlEncode(Convert.ToString(r["PaymentMethod"]) + " / " + Convert.ToString(r["PaymentStatus"]));
            lblTxn.Text = HttpUtility.HtmlEncode(Convert.ToString(r["TransactionReference"]));
        }
    }
}
