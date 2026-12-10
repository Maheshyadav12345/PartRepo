using System;

namespace ParkWise.Web
{
    // Sends each signed-in user to the home page of their role.
    public partial class _Default : BasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Redirect(HomeUrl(CurrentRole));
        }
    }
}
