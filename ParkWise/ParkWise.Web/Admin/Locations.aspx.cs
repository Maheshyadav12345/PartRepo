using System;
using System.Data;
using System.Web.UI.WebControls;
using ParkWise.BLL;

namespace ParkWise.Web.Admin
{
    public partial class Locations : BasePage
    {
        private readonly ParkingService parking = new ParkingService();

        protected override string RequiredRole { get { return "Admin"; } }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) BindGrid();
        }

        private void BindGrid()
        {
            gvLocations.DataSource = parking.GetAllLocations();
            gvLocations.DataBind();
        }

        private void ClearForm()
        {
            hfLocationId.Value = "0";
            txtName.Text = txtAddress.Text = txtCity.Text = txtRate.Text = "";
            chkActive.Checked = true;
            btnSave.Text = "Add location";
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            decimal rate;
            if (!decimal.TryParse(txtRate.Text, out rate))
            {
                UiHelper.Show(lblMessage, "Enter a valid hourly rate.", false);
                return;
            }

            ServiceResult result = parking.SaveLocation(int.Parse(hfLocationId.Value), txtName.Text, txtAddress.Text,
                                                        txtCity.Text, rate, chkActive.Checked);
            UiHelper.Show(lblMessage, result.Message, result.Success);
            if (result.Success) { ClearForm(); BindGrid(); }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
            lblMessage.Visible = false;
        }

        protected void gvLocations_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "EditRow") return;

            int id = (int)gvLocations.DataKeys[Convert.ToInt32(e.CommandArgument)].Value;
            DataRow row = parking.GetLocation(id);
            if (row == null) return;

            hfLocationId.Value = id.ToString();
            txtName.Text = (string)row["LocationName"];
            txtAddress.Text = (string)row["Address"];
            txtCity.Text = (string)row["City"];
            txtRate.Text = ((decimal)row["HourlyRate"]).ToString("0.00");
            chkActive.Checked = (bool)row["IsActive"];
            btnSave.Text = "Update location";
            lblMessage.Visible = false;
        }
    }
}
