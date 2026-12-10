using System;
using System.Web.UI;
using ParkWise.BLL;

namespace ParkWise.Web.Account
{
    public partial class ResetPassword : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;
            if (string.IsNullOrWhiteSpace(Request.QueryString["token"]))
            {
                pnlForm.Visible = false;
                UiHelper.Show(lblMessage, "This reset link is invalid. Please request a new one.", false);
            }
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            ServiceResult result = new PasswordResetService().ResetPassword(Request.QueryString["token"], txtPassword.Text);
            UiHelper.Show(lblMessage, result.Message, result.Success);
            if (result.Success) pnlForm.Visible = false;
        }
    }
}