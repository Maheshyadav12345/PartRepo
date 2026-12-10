using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography;
using ParkWise.DAL;
using ParkWise.DAL.Models;

namespace ParkWise.BLL
{
    public class ReservationService
    {
        public const int MinBookingMinutes = 30;
        public const int MaxBookingHours = 24;
        public const int MaxAdvanceDays = 30;
        public const int EarlyCheckInMinutes = 30;
        public static readonly string[] PaymentMethods = { "Cash", "UPI-Simulated", "Card-Simulated" };

        private const string RefAlphabet = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789"; // no 0/O/1/I

        private readonly ReservationRepository repo = new ReservationRepository();
        private readonly ParkingRepository parking = new ParkingRepository();

        /// <summary>Minutes before start time after which a booking can no longer be cancelled (Web.config, default 60).</summary>
        public static int CancellationCutoffMinutes
        {
            get
            {
                int v;
                return int.TryParse(ConfigurationManager.AppSettings["CancellationCutoffMinutes"], out v) && v >= 0 ? v : 60;
            }
        }

        // ---------- Rules ----------
        public static string ValidateWindow(DateTime start, DateTime end)
        {
            DateTime now = DateTime.Now;
            if (end <= start) return "End time must be after the start time.";
            if (start < now.AddMinutes(-5)) return "Start time cannot be in the past.";
            if (start > now.AddDays(MaxAdvanceDays)) return "Bookings can be made at most " + MaxAdvanceDays + " days ahead.";
            if ((end - start).TotalMinutes < MinBookingMinutes) return "Minimum booking is " + MinBookingMinutes + " minutes.";
            if ((end - start).TotalHours > MaxBookingHours) return "Maximum booking is " + MaxBookingHours + " hours.";
            return null;
        }

        /// <summary>Cancellable = still Confirmed AND the cancellation deadline has not passed. (Check-in changes status, so it is covered.)</summary>
        public static bool IsCancellable(string status, DateTime startTime)
        {
            return status == "Confirmed" && startTime > DateTime.Now.AddMinutes(CancellationCutoffMinutes);
        }

        // ---------- Booking ----------
        public ServiceResult Book(int userId, int slotId, int vehicleId, DateTime start, DateTime end)
        {
            string windowError = ValidateWindow(start, end);
            if (windowError != null) return ServiceResult.Fail(windowError);

            DataRow slot = parking.GetSlotInfo(slotId);
            if (slot == null || !(bool)slot["SlotActive"] || !(bool)slot["LocationActive"])
                return ServiceResult.Fail("This parking slot is not available.");

            DataRow vehicle = parking.GetVehicle(userId, vehicleId);
            if (vehicle == null) return ServiceResult.Fail("Select one of your registered vehicles.");

            string slotType = (string)slot["SlotType"], vehicleType = (string)vehicle["VehicleType"];
            if (!string.Equals(slotType, vehicleType, StringComparison.OrdinalIgnoreCase))
                return ServiceResult.Fail("This is a " + slotType + " slot but the selected vehicle is a " + vehicleType + ".");

            decimal rate = (decimal)slot["HourlyRate"];
            decimal estimate = BillingService.Calculate(rate, start, end);

            BookingResult result = null;
            string reference = null;
            for (int attempt = 0; attempt < 3 && result == null; attempt++)
            {
                reference = GenerateReference();
                try
                {
                    result = repo.CreateReservation(userId, slotId, vehicleId, start, end, rate, estimate, reference);
                }
                catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
                {
                    // Booking reference collision (extremely unlikely) - retry with a new one.
                }
            }
            if (result == null) return ServiceResult.Fail("Could not create the booking. Please try again.");

            switch (result.Outcome)
            {
                case BookingOutcome.Success:
                    return ServiceResult.Ok("Booking confirmed.", reference, result.ReservationId);
                case BookingOutcome.SlotUnavailable:
                    return ServiceResult.Fail("Sorry, this slot was just booked for an overlapping time. Please pick another slot.");
                case BookingOutcome.VehicleBusy:
                    return ServiceResult.Fail("This vehicle already has a reservation during that time.");
                case BookingOutcome.VehicleInvalid:
                    return ServiceResult.Fail("Select one of your registered vehicles.");
                default:
                    return ServiceResult.Fail("This parking slot is not available.");
            }
        }

        public static string GenerateReference()
        {
            byte[] bytes = new byte[6];
            using (var rng = RandomNumberGenerator.Create()) rng.GetBytes(bytes);
            string suffix = new string(bytes.Select(b => RefAlphabet[b % RefAlphabet.Length]).ToArray());
            return "PW" + DateTime.Now.ToString("yyMMdd") + "-" + suffix;
        }

        // ---------- Cancellation ----------
        public ServiceResult Cancel(int userId, int reservationId)
        {
            int cutoff = CancellationCutoffMinutes;
            bool done = repo.Cancel(reservationId, userId, DateTime.Now.AddMinutes(cutoff));
            return done
                ? ServiceResult.Ok("Booking cancelled.")
                : ServiceResult.Fail("This booking cannot be cancelled. It must be confirmed, not checked in, and cancelled at least "
                                     + cutoff + " minutes before the start time.");
        }

        // ---------- Queries ----------
        public DataTable GetByUser(int userId) { return repo.GetByUser(userId); }
        public DataTable GetToday() { return repo.GetToday(); }
        public DataTable GetAll(DateTime? from, DateTime? to, string status) { return repo.GetAll(from, to, status); }

        public DataRow GetDetail(string reference)
        {
            reference = (reference ?? "").Trim().ToUpperInvariant();
            return reference.Length == 0 ? null : repo.GetByReference(reference);
        }

        // ---------- Operator: check-in / check-out ----------
        public ServiceResult CheckIn(string reference, string plateSeenAtGate)
        {
            DataRow r = GetDetail(reference);
            if (r == null) return ServiceResult.Fail("Booking not found.");

            string status = (string)r["Status"];
            if (status == "CheckedIn") return ServiceResult.Fail("This vehicle is already checked in.");
            if (status != "Confirmed") return ServiceResult.Fail("Only confirmed bookings can be checked in (current status: " + status + ").");

            DateTime now = DateTime.Now;
            DateTime start = (DateTime)r["StartTime"], end = (DateTime)r["EndTime"];
            if (now < start.AddMinutes(-EarlyCheckInMinutes))
                return ServiceResult.Fail("Too early. Check-in opens " + EarlyCheckInMinutes + " minutes before the start time.");
            if (now >= end) return ServiceResult.Fail("The booking window has already ended.");

            if (ParkingService.NormalizePlate(plateSeenAtGate) != (string)r["VehicleNumber"])
                return ServiceResult.Fail("Vehicle number does not match the booking. Check-in refused.");

            return repo.CheckIn((int)r["ReservationId"], now)
                ? ServiceResult.Ok("Vehicle checked in.")
                : ServiceResult.Fail("Check-in failed. The booking state changed - reload and try again.");
        }

        public ServiceResult CheckOut(string reference, string paymentMethod)
        {
            if (!PaymentMethods.Contains(paymentMethod)) return ServiceResult.Fail("Choose a payment method.");

            DataRow r = GetDetail(reference);
            if (r == null) return ServiceResult.Fail("Booking not found.");
            if ((string)r["Status"] != "CheckedIn") return ServiceResult.Fail("Only checked-in vehicles can be checked out.");

            DateTime now = DateTime.Now;
            decimal final = BillingService.Calculate((decimal)r["HourlyRate"], (DateTime)r["CheckInTime"], now);
            string txn = "SIM-" + Guid.NewGuid().ToString("N").Substring(0, 12).ToUpperInvariant();

            return repo.CheckOut((int)r["ReservationId"], now, final, paymentMethod, txn)
                ? ServiceResult.Ok("Vehicle checked out.", final)
                : ServiceResult.Fail("Check-out failed. The booking state changed - reload and try again.");
        }
    }
}
