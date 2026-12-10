using System;
using System.Web.Security;
using System.Web.UI;
using ParkWise.BLL;
using ParkWise.DAL.Models;

namespace ParkWise.Web.Account
{
    public partial class Login : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            if (Session["UserId"] is int)
                Response.Redirect(BasePage.HomeUrl(Session["Role"] as string));

            if (Request.QueryString["registered"] == "1")
                UiHelper.Show(lblMessage, "Registration successful. Please sign in.", true);
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            UserInfo user = new UserService().Authenticate(txtEmail.Text, txtPassword.Text);
            if (user == null)
            {
                // One generic message: do not reveal whether the email exists.
                UiHelper.Show(lblMessage, "Invalid email or password, or the account is inactive.", false);
                return;
            }

            Session.Clear();
            Session["UserId"] = user.UserId;
            Session["FullName"] = user.FullName;
            Session["Role"] = user.RoleName;
            FormsAuthentication.SetAuthCookie(user.Email, false);

            Response.Redirect(BasePage.HomeUrl(user.RoleName));
        }
    }
}
