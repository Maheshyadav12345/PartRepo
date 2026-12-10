using System;
using System.Web.UI.WebControls;
using ParkWise.BLL;

namespace ParkWise.Web.Admin
{
    public partial class ManageSlots : BasePage
    {
        private readonly ParkingService parking = new ParkingService();

        protected override string RequiredRole { get { return "Admin"; } }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            ddlLocation.DataSource = parking.GetAllLocations();
            ddlLocation.DataBind();

            string preselect = Request.QueryString["locationId"];
            if (preselect != null && ddlLocation.Items.FindByValue(preselect) != null)
                ddlLocation.SelectedValue = preselect;

            BindSlots();
        }

        private int SelectedLocationId
        {
            get
            {
                int id;
                return int.TryParse(ddlLocation.SelectedValue, out id) ? id : 0;
            }
        }

        private void BindSlots()
        {
            gvSlots.DataSource = parking.GetSlots(SelectedLocationId);
            gvSlots.DataBind();
        }

        protected void ddlLocation_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblMessage.Visible = false;
            BindSlots();
        }

        protected void btnAddSlot_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid || SelectedLocationId == 0) return;
            ServiceResult result = parking.AddSlot(SelectedLocationId, txtSlotNumber.Text, ddlSlotType.SelectedValue);
            UiHelper.Show(lblMessage, result.Message, result.Success);
            if (result.Success) { txtSlotNumber.Text = ""; BindSlots(); }
        }

        protected void gvSlots_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "ToggleActive") return;

            int index = Convert.ToInt32(e.CommandArgument);
            int slotId = (int)gvSlots.DataKeys[index].Values["SlotId"];
            bool isActive = (bool)gvSlots.DataKeys[index].Values["IsActive"];

            ServiceResult result = parking.SetSlotActive(slotId, !isActive);
            UiHelper.Show(lblMessage, result.Message, result.Success);
            BindSlots();
        }
    }
}
