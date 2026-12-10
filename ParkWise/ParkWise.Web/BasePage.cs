using System;
using System.Web;
using System.Web.Security;
using System.Web.UI;

namespace ParkWise.Web
{
    /// <summary>
    /// Base class of every protected page: requires a signed-in session and, optionally, a specific role.
    /// Role-based access control lives here so a page cannot be reached by typing its URL.
    /// </summary>
    public class BasePage : Page
    {
        protected virtual string RequiredRole { get { return null; } }

        protected int CurrentUserId
        {
            get { return Session["UserId"] is int ? (int)Session["UserId"] : 0; }
        }

        protected string CurrentRole { get { return Session["Role"] as string; } }

        public static string HomeUrl(string role)
        {
            switch (role)
            {
                case "Admin": return "~/Admin/Dashboard.aspx";
                case "Operator": return "~/Operator/ManageParking.aspx";
                case "Customer": return "~/Customer/SearchParking.aspx";
                default: return "~/Account/Login.aspx";
            }
        }

        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);

            // Do not let the browser cache protected pages (back button after logout).
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetNoStore();

            if (CurrentUserId == 0)
            {
                FormsAuthentication.SignOut();
                Response.Redirect("~/Account/Login.aspx", true);
            }
            if (RequiredRole != null && CurrentRole != RequiredRole)
            {
                Response.Redirect("~/AccessDenied.aspx", true);
            }
        }
    }
}
