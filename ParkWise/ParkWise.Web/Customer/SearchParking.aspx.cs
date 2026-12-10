using System;
using System.Data;
using System.Web;
using System.Web.UI.WebControls;
using ParkWise.BLL;

namespace ParkWise.Web.Customer
{
    public partial class SearchParking : BasePage
    {
        private readonly ParkingService parking = new ParkingService();

        protected override string RequiredRole { get { return "Customer"; } }

        // The searched window is kept in ViewState so "Book" uses exactly what was searched.
        private DateTime SearchStart { get { return (DateTime)ViewState["Start"]; } }
        private DateTime SearchEnd { get { return (DateTime)ViewState["End"]; } }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            ddlCity.Items.Add(new ListItem("All cities", ""));
            foreach (DataRow r in parking.GetCities().Rows)
                ddlCity.Items.Add(new ListItem((string)r["City"], (string)r["City"]));

            DateTime start = UiHelper.RoundedHourFromNow(1);
            txtStart.Text = start.ToString(UiHelper.LocalFormat);
            txtEnd.Text = start.AddHours(2).ToString(UiHelper.LocalFormat);
            txtStart.Attributes["min"] = DateTime.Now.ToString(UiHelper.LocalFormat);
            txtEnd.Attributes["min"] = DateTime.Now.ToString(UiHelper.LocalFormat);
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            DateTime start, end;
            if (!UiHelper.TryParseLocal(txtStart.Text, out start) || !UiHelper.TryParseLocal(txtEnd.Text, out end))
            {
                UiHelper.Show(lblMessage, "Enter a valid arrival and leaving date/time.", false);
                return;
            }
            string error = ReservationService.ValidateWindow(start, end);
            if (error != null) { UiHelper.Show(lblMessage, error, false); return; }

            lblMessage.Visible = false;
            ViewState["Start"] = start;
            ViewState["End"] = end;
            pnlSlots.Visible = false;

            gvLocations.DataSource = parking.GetLocationAvailability(ddlCity.SelectedValue, start, end, ddlSlotType.SelectedValue);
            gvLocations.DataBind();
        }

        protected void gvLocations_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "ViewSlots" || ViewState["Start"] == null) return;

            int index = Convert.ToInt32(e.CommandArgument);
            int locationId = (int)gvLocations.DataKeys[index].Values["LocationId"];
            lblSelectedLocation.Text = HttpUtility.HtmlEncode((string)gvLocations.DataKeys[index].Values["LocationName"]);

            gvSlots.DataSource = parking.GetAvailableSlots(locationId, SearchStart, SearchEnd, ddlSlotType.SelectedValue);
            gvSlots.DataBind();
            pnlSlots.Visible = true;
        }

        protected void gvSlots_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "BookSlot" || ViewState["Start"] == null) return;

            int index = Convert.ToInt32(e.CommandArgument);
            int slotId = (int)gvSlots.DataKeys[index].Value;
            Response.Redirect(string.Format("~/Customer/BookParking.aspx?slotId={0}&start={1}&end={2}",
                slotId,
                HttpUtility.UrlEncode(SearchStart.ToString(UiHelper.LocalFormat)),
                HttpUtility.UrlEncode(SearchEnd.ToString(UiHelper.LocalFormat))));
        }
    }
}
