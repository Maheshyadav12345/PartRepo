using System;
using System.Web.UI;
using ParkWise.BLL;

namespace ParkWise.Web.Account
{
    public partial class Register : Page
    {
        protected void btnRegister_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            ServiceResult result = new UserService().Register(txtName.Text, txtEmail.Text, txtPhone.Text, txtPassword.Text);
            if (result.Success)
                Response.Redirect("~/Account/Login.aspx?registered=1");
            else
                UiHelper.Show(lblMessage, result.Message, false);
        }
    }
}
