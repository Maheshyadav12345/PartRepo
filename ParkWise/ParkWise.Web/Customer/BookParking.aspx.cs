using System;
using System.Data;
using System.Web;
using System.Web.UI.WebControls;
using ParkWise.BLL;

namespace ParkWise.Web.Customer
{
    public partial class BookParking : BasePage
    {
        private int slotId;
        private DateTime start, end;
        private readonly ParkingService parking = new ParkingService();

        protected override string RequiredRole { get { return "Customer"; } }

        protected void Page_Load(object sender, EventArgs e)
        {
            // Slot and time window travel in the query string; re-validate them on every request.
            if (!int.TryParse(Request.QueryString["slotId"], out slotId) ||
                !UiHelper.TryParseLocal(Request.QueryString["start"], out start) ||
                !UiHelper.TryParseLocal(Request.QueryString["end"], out end))
            {
                Response.Redirect("~/Customer/SearchParking.aspx");
                return;
            }

            if (IsPostBack) return;

            DataRow slot = parking.GetSlotInfo(slotId);
            string error = ReservationService.ValidateWindow(start, end);
            if (slot == null || error != null)
            {
                pnlForm.Visible = false;
                UiHelper.Show(lblMessage, error ?? "Slot not found.", false);
                return;
            }

            decimal rate = (decimal)slot["HourlyRate"];
            string slotType = (string)slot["SlotType"];
            lblLocation.Text = HttpUtility.HtmlEncode((string)slot["LocationName"]);
            lblSlot.Text = HttpUtility.HtmlEncode(slot["SlotNumber"] + " (" + slotType + ")");
            lblStart.Text = start.ToString("dd MMM yyyy, HH:mm");
            lblEnd.Text = end.ToString("dd MMM yyyy, HH:mm");
            lblRate.Text = "₹" + rate.ToString("N2") + " per hour";
            lblHours.Text = BillingService.BillableHours(start, end).ToString();
            lblEstimate.Text = "₹" + BillingService.Calculate(rate, start, end).ToString("N2");

            DataView vehicles = new DataView(parking.GetVehicles(CurrentUserId));
            vehicles.RowFilter = "VehicleType = '" + slotType.Replace("'", "''") + "'";
            if (vehicles.Count == 0)
            {
                pnlVehicle.Visible = false;
                pnlNoVehicle.Visible = true;
            }
            else
            {
                foreach (DataRowView v in vehicles)
                    ddlVehicle.Items.Add(new ListItem(v["VehicleNumber"] + " (" + v["VehicleType"] + ")", v["VehicleId"].ToString()));
            }
        }

        protected void btnConfirm_Click(object sender, EventArgs e)
        {
            int vehicleId;
            if (!int.TryParse(ddlVehicle.SelectedValue, out vehicleId))
            {
                UiHelper.Show(lblMessage, "Select a vehicle.", false);
                return;
            }

            ServiceResult result = new ReservationService().Book(CurrentUserId, slotId, vehicleId, start, end);
            if (result.Success)
            {
                pnlForm.Visible = false;
                pnlSuccess.Visible = true;
                lblRef.Text = HttpUtility.HtmlEncode((string)result.Data);
                lblMessage.Visible = false;
            }
            else
            {
                UiHelper.Show(lblMessage, result.Message, false);
            }
        }
    }
}
