using System;
using System.Data;
using ParkWise.BLL;

namespace ParkWise.Web.Admin
{
    public partial class Dashboard : BasePage
    {
        protected override string RequiredRole { get { return "Admin"; } }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            DataRow s = new ReportService().GetDashboardStats();
            lblLocations.Text = s["TotalLocations"].ToString();
            lblSlots.Text = s["TotalSlots"].ToString();
            lblToday.Text = s["TodayReservations"].ToString();
            lblParked.Text = s["VehiclesParked"].ToString();
            lblCustomers.Text = s["TotalCustomers"].ToString();
            lblTodayRevenue.Text = "₹" + ((decimal)s["TodayRevenue"]).ToString("N2");
            lblMonthRevenue.Text = "₹" + ((decimal)s["MonthRevenue"]).ToString("N2");

            gvToday.DataSource = new ReservationService().GetToday();
            gvToday.DataBind();
        }
    }
}
