using System;
using ParkWise.BLL;

namespace ParkWise.Web.Admin
{
    public partial class Reservations : BasePage
    {
        protected override string RequiredRole { get { return "Admin"; } }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) Bind();
        }

        protected void btnFilter_Click(object sender, EventArgs e)
        {
            Bind();
        }

        private void Bind()
        {
            DateTime from, to;
            DateTime? f = DateTime.TryParse(txtFrom.Text, out from) ? from : (DateTime?)null;
            DateTime? t = DateTime.TryParse(txtTo.Text, out to) ? to : (DateTime?)null;

            gvReservations.DataSource = new ReservationService().GetAll(f, t, ddlStatus.SelectedValue);
            gvReservations.DataBind();
        }
    }
}
