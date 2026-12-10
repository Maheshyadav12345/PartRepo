using System;
using ParkWise.BLL;

namespace ParkWise.Web.Customer
{
    public partial class MyVehicles : BasePage
    {
        protected override string RequiredRole { get { return "Customer"; } }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) BindGrid();
        }

        private void BindGrid()
        {
            gvVehicles.DataSource = new ParkingService().GetVehicles(CurrentUserId);
            gvVehicles.DataBind();
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;
            ServiceResult result = new ParkingService().AddVehicle(CurrentUserId, txtNumber.Text, ddlType.SelectedValue);
            UiHelper.Show(lblMessage, result.Message, result.Success);
            if (result.Success) { txtNumber.Text = ""; BindGrid(); }
        }
    }
}
