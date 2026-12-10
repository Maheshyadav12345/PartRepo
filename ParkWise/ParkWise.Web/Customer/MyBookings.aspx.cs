using System;
using System.Web.UI.WebControls;
using ParkWise.BLL;

namespace ParkWise.Web.Customer
{
    public partial class MyBookings : BasePage
    {
        protected override string RequiredRole { get { return "Customer"; } }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) BindGrid();
        }

        private void BindGrid()
        {
            gvBookings.DataSource = new ReservationService().GetByUser(CurrentUserId);
            gvBookings.DataBind();
        }

        protected bool CanCancel(object status, object startTime)
        {
            return ReservationService.IsCancellable(Convert.ToString(status), Convert.ToDateTime(startTime));
        }

        protected void gvBookings_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "CancelBooking") return;

            int reservationId = Convert.ToInt32(e.CommandArgument);
            // UserId is part of the cancel statement, so a customer can only cancel their own booking.
            ServiceResult result = new ReservationService().Cancel(CurrentUserId, reservationId);
            UiHelper.Show(lblMessage, result.Message, result.Success);
            BindGrid();
        }
    }
}
