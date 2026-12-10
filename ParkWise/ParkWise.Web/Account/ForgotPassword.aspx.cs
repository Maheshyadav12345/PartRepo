using System;
using System.Configuration;
using System.Web.UI;
using ParkWise.BLL;

namespace ParkWise.Web.Account
{
    public partial class ForgotPassword : Page
    {
        protected void btnSend_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            // In production set AppBaseUrl in Web.config (for example https://parkwise.example.com)
            // so the link cannot be influenced by the request's Host header.
            string root = ConfigurationManager.AppSettings["AppBaseUrl"];
            if (string.IsNullOrWhiteSpace(root))
                root = Request.Url.GetLeftPart(UriPartial.Authority);
            string resetUrl = root.TrimEnd('/') + ResolveUrl("~/Account/ResetPassword.aspx");

            new PasswordResetService().RequestReset(txtEmail.Text, resetUrl, Server.MapPath("~/App_Data/Logs"));

            // Same message whether or not the email exists.
            UiHelper.Show(lblMessage,
                "If an account with that email exists, a password reset link has been sent. It is valid for 30 minutes.", true);
            btnSend.Enabled = false;
        }
    }
}