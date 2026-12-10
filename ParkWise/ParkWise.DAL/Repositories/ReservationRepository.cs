using System;
using System.Data;
using System.Data.SqlClient;
using ParkWise.DAL.Models;

namespace ParkWise.DAL
{
    public class ReservationRepository
    {
        private readonly DbConnectionFactory factory = new DbConnectionFactory();

        // Shared SELECT used by "my bookings", operator desk, admin list and invoice.
        private const string DetailColumns =
            " r.ReservationId, r.BookingReference, r.UserId, u.FullName, u.Phone, v.VehicleNumber, v.VehicleType, " +
            "l.LocationName, l.Address, s.SlotNumber, s.SlotType, r.StartTime, r.EndTime, r.HourlyRate, " +
            "r.EstimatedAmount, r.FinalAmount, r.Status, pl.CheckInTime, pl.CheckOutTime, " +
            "p.PaymentMethod, p.PaymentStatus, p.TransactionReference, p.PaidAt " +
            "FROM Reservations r " +
            "INNER JOIN Users u ON u.UserId = r.UserId " +
            "INNER JOIN Vehicles v ON v.VehicleId = r.VehicleId " +
            "INNER JOIN ParkingSlots s ON s.SlotId = r.SlotId " +
            "INNER JOIN ParkingLocations l ON l.LocationId = s.LocationId " +
            "LEFT JOIN ParkingLogs pl ON pl.ReservationId = r.ReservationId " +
            "LEFT JOIN Payments p ON p.ReservationId = r.ReservationId ";

        private const string OverlapStatuses = "Status IN ('Confirmed','CheckedIn')";

        /// <summary>
        /// Creates a reservation without allowing double booking.
        /// SERIALIZABLE transaction + UPDLOCK/HOLDLOCK on the slot row: two customers booking the same slot
        /// are forced to queue on that row, so the second one sees the first one's reservation in the overlap check.
        /// </summary>
        public BookingResult CreateReservation(int userId, int slotId, int vehicleId, DateTime start, DateTime end,
                                               decimal hourlyRate, decimal estimatedAmount, string bookingReference)
        {
            using (SqlConnection con = factory.CreateConnection())
            {
                con.Open();
                // Disposing an uncommitted transaction rolls it back, so every early return below is safe.
                using (SqlTransaction tx = con.BeginTransaction(IsolationLevel.Serializable))
                {
                    // 1. Lock the slot row and make sure the slot is still active.
                    object active;
                    using (SqlCommand cmd = DbHelper.Cmd(con,
                        "SELECT IsActive FROM ParkingSlots WITH (UPDLOCK, HOLDLOCK) WHERE SlotId = @S", tx)
                        .With("@S", SqlDbType.Int, slotId))
                    {
                        active = cmd.ExecuteScalar();
                    }
                    if (active == null || !(bool)active)
                        return new BookingResult { Outcome = BookingOutcome.SlotInactive };

                    // 2. The vehicle must belong to the user.
                    if (Count(con, tx, "SELECT COUNT(1) FROM Vehicles WHERE VehicleId = @V AND UserId = @U", c =>
                    {
                        c.With("@V", SqlDbType.Int, vehicleId);
                        c.With("@U", SqlDbType.Int, userId);
                    }) == 0)
                        return new BookingResult { Outcome = BookingOutcome.VehicleInvalid };

                    // 3. Overlap check on the slot: existing.Start < requested.End AND existing.End > requested.Start
                    if (Count(con, tx,
                        "SELECT COUNT(1) FROM Reservations WHERE SlotId = @S AND " + OverlapStatuses +
                        " AND StartTime < @End AND EndTime > @Start", c =>
                    {
                        c.With("@S", SqlDbType.Int, slotId);
                        c.With("@Start", SqlDbType.DateTime2, start);
                        c.With("@End", SqlDbType.DateTime2, end);
                    }) > 0)
                        return new BookingResult { Outcome = BookingOutcome.SlotUnavailable };

                    // 4. The same vehicle cannot be parked in two places at once.
                    if (Count(con, tx,
                        "SELECT COUNT(1) FROM Reservations WHERE VehicleId = @V AND " + OverlapStatuses +
                        " AND StartTime < @End AND EndTime > @Start", c =>
                    {
                        c.With("@V", SqlDbType.Int, vehicleId);
                        c.With("@Start", SqlDbType.DateTime2, start);
                        c.With("@End", SqlDbType.DateTime2, end);
                    }) > 0)
                        return new BookingResult { Outcome = BookingOutcome.VehicleBusy };

                    // 5. No conflict: insert.
                    int id;
                    using (SqlCommand cmd = DbHelper.Cmd(con,
                        "INSERT INTO Reservations (BookingReference, UserId, SlotId, VehicleId, StartTime, EndTime, " +
                        "HourlyRate, EstimatedAmount, Status) OUTPUT INSERTED.ReservationId " +
                        "VALUES (@Ref, @U, @S, @V, @Start, @End, @Rate, @Est, 'Confirmed')", tx)
                        .With("@Ref", SqlDbType.VarChar, bookingReference)
                        .With("@U", SqlDbType.Int, userId)
                        .With("@S", SqlDbType.Int, slotId)
                        .With("@V", SqlDbType.Int, vehicleId)
                        .With("@Start", SqlDbType.DateTime2, start)
                        .With("@End", SqlDbType.DateTime2, end)
                        .With("@Rate", SqlDbType.Decimal, hourlyRate)
                        .With("@Est", SqlDbType.Decimal, estimatedAmount))
                    {
                        id = (int)cmd.ExecuteScalar();
                    }

                    tx.Commit();
                    return new BookingResult { Outcome = BookingOutcome.Success, ReservationId = id };
                }
            }
        }

        private static int Count(SqlConnection con, SqlTransaction tx, string sql, Action<SqlCommand> bind)
        {
            using (SqlCommand cmd = DbHelper.Cmd(con, sql, tx))
            {
                bind(cmd);
                return (int)cmd.ExecuteScalar();
            }
        }

        // ---------- Queries ----------
        public DataTable GetByUser(int userId)
        {
            return DbHelper.Query(factory,
                "SELECT TOP (500)" + DetailColumns + "WHERE r.UserId = @U ORDER BY r.StartTime DESC",
                c => c.With("@U", SqlDbType.Int, userId));
        }

        public DataRow GetByReference(string bookingReference)
        {
            DataTable t = DbHelper.Query(factory,
                "SELECT" + DetailColumns + "WHERE r.BookingReference = @Ref",
                c => c.With("@Ref", SqlDbType.VarChar, bookingReference));
            return t.Rows.Count == 0 ? null : t.Rows[0];
        }

        /// <summary>Operator desk list: today's bookings plus anything still checked in.</summary>
        public DataTable GetToday()
        {
            return DbHelper.Query(factory,
                "SELECT" + DetailColumns +
                "WHERE (CAST(r.StartTime AS DATE) = CAST(SYSDATETIME() AS DATE) OR r.Status = 'CheckedIn') " +
                "ORDER BY r.StartTime");
        }

        public DataTable GetAll(DateTime? from, DateTime? to, string status)
        {
            return DbHelper.Query(factory,
                "SELECT TOP (500)" + DetailColumns +
                "WHERE (@From IS NULL OR r.StartTime >= @From) " +
                "AND (@To IS NULL OR r.StartTime < DATEADD(DAY, 1, @To)) " +
                "AND (@Status IS NULL OR r.Status = @Status) ORDER BY r.StartTime DESC",
                c =>
                {
                    c.With("@From", SqlDbType.DateTime2, from);
                    c.With("@To", SqlDbType.DateTime2, to);
                    c.With("@Status", SqlDbType.VarChar, string.IsNullOrEmpty(status) ? null : status);
                });
        }

        // ---------- State changes ----------
        /// <summary>Cancels only a Confirmed booking that has not checked in and starts after the deadline.</summary>
        public bool Cancel(int reservationId, int userId, DateTime latestStartAllowed)
        {
            int rows = DbHelper.NonQuery(factory,
                "UPDATE Reservations SET Status = 'Cancelled' " +
                "WHERE ReservationId = @Id AND UserId = @U AND Status = 'Confirmed' AND StartTime > @Deadline " +
                "AND NOT EXISTS (SELECT 1 FROM ParkingLogs WHERE ReservationId = @Id)",
                c =>
                {
                    c.With("@Id", SqlDbType.Int, reservationId);
                    c.With("@U", SqlDbType.Int, userId);
                    c.With("@Deadline", SqlDbType.DateTime2, latestStartAllowed);
                });
            return rows == 1;
        }

        public bool CheckIn(int reservationId, DateTime checkInTime)
        {
            using (SqlConnection con = factory.CreateConnection())
            {
                con.Open();
                using (SqlTransaction tx = con.BeginTransaction())
                {
                    int rows;
                    using (SqlCommand cmd = DbHelper.Cmd(con,
                        "UPDATE Reservations SET Status = 'CheckedIn' WHERE ReservationId = @Id AND Status = 'Confirmed'", tx)
                        .With("@Id", SqlDbType.Int, reservationId))
                    {
                        rows = cmd.ExecuteNonQuery();
                    }
                    if (rows != 1) return false;

                    using (SqlCommand cmd = DbHelper.Cmd(con,
                        "INSERT INTO ParkingLogs (ReservationId, CheckInTime) VALUES (@Id, @T)", tx)
                        .With("@Id", SqlDbType.Int, reservationId)
                        .With("@T", SqlDbType.DateTime2, checkInTime))
                    {
                        cmd.ExecuteNonQuery();
                    }
                    tx.Commit();
                    return true;
                }
            }
        }

        /// <summary>Closes the log, completes the reservation and records the (simulated) payment atomically.</summary>
        public bool CheckOut(int reservationId, DateTime checkOutTime, decimal finalAmount,
                             string paymentMethod, string transactionReference)
        {
            using (SqlConnection con = factory.CreateConnection())
            {
                con.Open();
                using (SqlTransaction tx = con.BeginTransaction())
                {
                    int rows;
                    using (SqlCommand cmd = DbHelper.Cmd(con,
                        "UPDATE Reservations SET Status = 'Completed', FinalAmount = @Amt " +
                        "WHERE ReservationId = @Id AND Status = 'CheckedIn'", tx)
                        .With("@Id", SqlDbType.Int, reservationId)
                        .With("@Amt", SqlDbType.Decimal, finalAmount))
                    {
                        rows = cmd.ExecuteNonQuery();
                    }
                    if (rows != 1) return false;

                    using (SqlCommand cmd = DbHelper.Cmd(con,
                        "UPDATE ParkingLogs SET CheckOutTime = @T WHERE ReservationId = @Id AND CheckOutTime IS NULL", tx)
                        .With("@Id", SqlDbType.Int, reservationId)
                        .With("@T", SqlDbType.DateTime2, checkOutTime))
                    {
                        cmd.ExecuteNonQuery();
                    }

                    using (SqlCommand cmd = DbHelper.Cmd(con,
                        "INSERT INTO Payments (ReservationId, Amount, PaymentMethod, PaymentStatus, TransactionReference, PaidAt) " +
                        "VALUES (@Id, @Amt, @Method, 'Paid', @Txn, @T)", tx)
                        .With("@Id", SqlDbType.Int, reservationId)
                        .With("@Amt", SqlDbType.Decimal, finalAmount)
                        .With("@Method", SqlDbType.VarChar, paymentMethod)
                        .With("@Txn", SqlDbType.VarChar, transactionReference)
                        .With("@T", SqlDbType.DateTime2, checkOutTime))
                    {
                        cmd.ExecuteNonQuery();
                    }
                    tx.Commit();
                    return true;
                }
            }
        }
    }
}
