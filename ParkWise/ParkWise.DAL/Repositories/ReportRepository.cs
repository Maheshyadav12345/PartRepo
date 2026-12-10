using System;
using System.Data;

namespace ParkWise.DAL
{
    public class ReportRepository
    {
        private readonly DbConnectionFactory factory = new DbConnectionFactory();

        public DataRow GetDashboardStats()
        {
            return DbHelper.Query(factory, "usp_GetDashboardStats", null, CommandType.StoredProcedure).Rows[0];
        }

        public DataTable GetDailyRevenue(DateTime from, DateTime to)
        {
            return DbHelper.Query(factory, "usp_GetDailyRevenue", c =>
            {
                c.With("@FromDate", SqlDbType.Date, from.Date);
                c.With("@ToDate", SqlDbType.Date, to.Date);
            }, CommandType.StoredProcedure);
        }

        public DataTable GetMonthlyRevenue(int year)
        {
            return DbHelper.Query(factory, "usp_GetMonthlyRevenue",
                c => c.With("@Year", SqlDbType.Int, year), CommandType.StoredProcedure);
        }

        public DataTable GetTopLocations(DateTime from, DateTime to)
        {
            return DbHelper.Query(factory, "usp_GetTopLocations", c =>
            {
                c.With("@FromDate", SqlDbType.Date, from.Date);
                c.With("@ToDate", SqlDbType.Date, to.Date);
            }, CommandType.StoredProcedure);
        }
    }
}
