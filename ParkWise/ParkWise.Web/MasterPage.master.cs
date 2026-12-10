using System;
using System.Text;
using System.Web;
using System.Web.Security;
using System.Web.UI;

namespace ParkWise.Web
{
    public partial class SiteMaster : MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            string role = Session["Role"] as string;
            var sb = new StringBuilder();

            switch (role)
            {
                case "Admin":
                    Add(sb, "Dashboard", "~/Admin/Dashboard.aspx");
                    Add(sb, "Locations", "~/Admin/Locations.aspx");
                    Add(sb, "Slots", "~/Admin/ManageSlots.aspx");
                    Add(sb, "Reservations", "~/Admin/Reservations.aspx");
                    Add(sb, "Customers", "~/Admin/Customers.aspx");
                    Add(sb, "Reports", "~/Admin/Reports.aspx");
                    break;
                case "Operator":
                    Add(sb, "Parking Desk", "~/Operator/ManageParking.aspx");
                    break;
                case "Customer":
                    Add(sb, "Find Parking", "~/Customer/SearchParking.aspx");
                    Add(sb, "My Bookings", "~/Customer/MyBookings.aspx");
                    Add(sb, "My Vehicles", "~/Customer/MyVehicles.aspx");
                    break;
                default:
                    Add(sb, "Login", "~/Account/Login.aspx");
                    Add(sb, "Register", "~/Account/Register.aspx");
                    break;
            }
            litNav.Text = sb.ToString();

            bool signedIn = role != null;
            lnkLogout.Visible = signedIn;
            lblUser.Visible = signedIn;
            if (signedIn)
                lblUser.Text = HttpUtility.HtmlEncode(Convert.ToString(Session["FullName"]) + " (" + role + ")");
        }

        private void Add(StringBuilder sb, string text, string url)
        {
            sb.Append("<li class=\"nav-item\"><a class=\"nav-link\" href=\"")
              .Append(HttpUtility.HtmlAttributeEncode(ResolveUrl(url))).Append("\">")
              .Append(HttpUtility.HtmlEncode(text)).Append("</a></li>");
        }

        protected void lnkLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            FormsAuthentication.SignOut();
            Response.Redirect("~/Account/Login.aspx");
        }
    }
}
