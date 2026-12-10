using System;
using System.Web.UI.WebControls;
using ParkWise.BLL;

namespace ParkWise.Web.Admin
{
    public partial class Customers : BasePage
    {
        protected override string RequiredRole { get { return "Admin"; } }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) BindGrid();
        }

        private void BindGrid()
        {
            gvCustomers.DataSource = new UserService().GetCustomers();
            gvCustomers.DataBind();
        }

        protected void gvCustomers_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "ToggleActive") return;

            int index = Convert.ToInt32(e.CommandArgument);
            int userId = (int)gvCustomers.DataKeys[index].Values["UserId"];
            bool isActive = (bool)gvCustomers.DataKeys[index].Values["IsActive"];

            new UserService().SetActive(userId, !isActive);
            UiHelper.Show(lblMessage, isActive ? "Customer deactivated." : "Customer activated.", true);
            BindGrid();
        }
    }
}
