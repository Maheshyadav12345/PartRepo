using System;
using System.Data;
using ParkWise.BLL;

namespace ParkWise.Web.Admin
{
    public partial class Reports : BasePage
    {
        protected override string RequiredRole { get { return "Admin"; } }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            txtFrom.Text = DateTime.Today.AddDays(-30).ToString("yyyy-MM-dd");
            txtTo.Text = DateTime.Today.ToString("yyyy-MM-dd");
            txtYear.Text = DateTime.Today.Year.ToString();
            Run();
        }

        protected void btnRun_Click(object sender, EventArgs e)
        {
            Run();
        }

        private void Run()
        {
            DateTime from, to;
            int year;
            if (!DateTime.TryParse(txtFrom.Text, out from) || !DateTime.TryParse(txtTo.Text, out to) || to < from)
            {
                UiHelper.Show(lblMessage, "Enter a valid date range (From must not be after To).", false);
                return;
            }
            if (!int.TryParse(txtYear.Text, out year) || year < 2000 || year > 2100) year = DateTime.Today.Year;

            lblMessage.Visible = false;
            var reports = new ReportService();

            DataTable daily = reports.GetDailyRevenue(from, to);
            gvDaily.DataSource = daily;
            gvDaily.DataBind();

            decimal total = 0;
            foreach (DataRow r in daily.Rows) total += (decimal)r["Revenue"];
            lblTotal.Text = "₹" + total.ToString("N2");

            gvMonthly.DataSource = reports.GetMonthlyRevenue(year);
            gvMonthly.DataBind();

            gvTop.DataSource = reports.GetTopLocations(from, to);
            gvTop.DataBind();
        }
    }
}
