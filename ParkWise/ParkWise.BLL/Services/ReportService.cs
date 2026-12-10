using System;
using System.Data;
using ParkWise.DAL;

namespace ParkWise.BLL
{
    public class ReportService
    {
        private readonly ReportRepository repo = new ReportRepository();

        public DataRow GetDashboardStats() { return repo.GetDashboardStats(); }
        public DataTable GetDailyRevenue(DateTime from, DateTime to) { return repo.GetDailyRevenue(from, to); }
        public DataTable GetMonthlyRevenue(int year) { return repo.GetMonthlyRevenue(year); }
        public DataTable GetTopLocations(DateTime from, DateTime to) { return repo.GetTopLocations(from, to); }
    }
}
