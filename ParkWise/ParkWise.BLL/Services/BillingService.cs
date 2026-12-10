using System;

namespace ParkWise.BLL
{
    /// <summary>
    /// Billing policy: any partial hour is rounded UP to the next full hour, with a minimum of one hour.
    /// Example: Rs 40/hour, 2h 10m parked -> 3 billable hours -> Rs 120.
    /// </summary>
    public static class BillingService
    {
        public static int BillableHours(DateTime start, DateTime end)
        {
            long ticks = (end - start).Ticks;
            if (ticks <= 0) return 1;
            long hours = (ticks + TimeSpan.TicksPerHour - 1) / TimeSpan.TicksPerHour;
            return (int)Math.Max(1, hours);
        }

        public static decimal Calculate(decimal hourlyRate, DateTime start, DateTime end)
        {
            return hourlyRate * BillableHours(start, end);
        }
    }
}
