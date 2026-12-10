using System;
using System.Data;
using System.Data.SqlClient;

namespace ParkWise.DAL
{
    /// <summary>Locations, slots, availability search and customer vehicles.</summary>
    public class ParkingRepository
    {
        private readonly DbConnectionFactory factory = new DbConnectionFactory();

        // ---------- Locations ----------
        public DataTable GetCities()
        {
            return DbHelper.Query(factory,
                "SELECT DISTINCT City FROM ParkingLocations WHERE IsActive = 1 ORDER BY City");
        }

        public DataTable GetAllLocations()
        {
            return DbHelper.Query(factory,
                "SELECT LocationId, LocationName, Address, City, HourlyRate, IsActive " +
                "FROM ParkingLocations ORDER BY City, LocationName");
        }

        public DataRow GetLocation(int locationId)
        {
            DataTable t = DbHelper.Query(factory,
                "SELECT LocationId, LocationName, Address, City, HourlyRate, IsActive FROM ParkingLocations WHERE LocationId = @Id",
                c => c.With("@Id", SqlDbType.Int, locationId));
            return t.Rows.Count == 0 ? null : t.Rows[0];
        }

        public void SaveLocation(int locationId, string name, string address, string city, decimal rate, bool isActive)
        {
            Action<SqlCommand> bind = c =>
            {
                c.With("@Id", SqlDbType.Int, locationId);
                c.With("@Name", SqlDbType.NVarChar, name);
                c.With("@Address", SqlDbType.NVarChar, address);
                c.With("@City", SqlDbType.NVarChar, city);
                c.With("@Rate", SqlDbType.Decimal, rate);
                c.With("@Active", SqlDbType.Bit, isActive);
            };

            if (locationId == 0)
                DbHelper.NonQuery(factory,
                    "INSERT INTO ParkingLocations (LocationName, Address, City, HourlyRate, IsActive) " +
                    "VALUES (@Name, @Address, @City, @Rate, @Active)", bind);
            else
                DbHelper.NonQuery(factory,
                    "UPDATE ParkingLocations SET LocationName=@Name, Address=@Address, City=@City, " +
                    "HourlyRate=@Rate, IsActive=@Active WHERE LocationId=@Id", bind);
        }

        // ---------- Slots ----------
        public DataTable GetSlots(int locationId)
        {
            return DbHelper.Query(factory,
                "SELECT SlotId, SlotNumber, SlotType, IsActive FROM ParkingSlots WHERE LocationId = @L ORDER BY SlotNumber",
                c => c.With("@L", SqlDbType.Int, locationId));
        }

        /// <returns>false when the slot number already exists at this location.</returns>
        public bool AddSlot(int locationId, string slotNumber, string slotType)
        {
            try
            {
                DbHelper.NonQuery(factory,
                    "INSERT INTO ParkingSlots (LocationId, SlotNumber, SlotType) VALUES (@L, @N, @T)", c =>
                    {
                        c.With("@L", SqlDbType.Int, locationId);
                        c.With("@N", SqlDbType.VarChar, slotNumber);
                        c.With("@T", SqlDbType.VarChar, slotType);
                    });
                return true;
            }
            catch (SqlException ex) when (DbHelper.IsDuplicateKey(ex))
            {
                return false;
            }
        }

        public void SetSlotActive(int slotId, bool isActive)
        {
            DbHelper.NonQuery(factory, "UPDATE ParkingSlots SET IsActive = @A WHERE SlotId = @Id", c =>
            {
                c.With("@A", SqlDbType.Bit, isActive);
                c.With("@Id", SqlDbType.Int, slotId);
            });
        }

        public bool HasFutureReservations(int slotId)
        {
            object n = DbHelper.Scalar(factory,
                "SELECT COUNT(1) FROM Reservations WHERE SlotId = @S AND Status IN ('Confirmed','CheckedIn') AND EndTime > SYSDATETIME()",
                c => c.With("@S", SqlDbType.Int, slotId));
            return (int)n > 0;
        }

        /// <summary>Slot + its location (name, rate, active flags). Null when not found.</summary>
        public DataRow GetSlotInfo(int slotId)
        {
            DataTable t = DbHelper.Query(factory,
                "SELECT s.SlotId, s.LocationId, s.SlotNumber, s.SlotType, s.IsActive AS SlotActive, " +
                "l.LocationName, l.HourlyRate, l.IsActive AS LocationActive " +
                "FROM ParkingSlots s INNER JOIN ParkingLocations l ON l.LocationId = s.LocationId WHERE s.SlotId = @S",
                c => c.With("@S", SqlDbType.Int, slotId));
            return t.Rows.Count == 0 ? null : t.Rows[0];
        }

        // ---------- Availability (time-range based, never a permanent "Available" flag) ----------
        public DataTable GetLocationAvailability(string city, DateTime start, DateTime end, string slotType)
        {
            return DbHelper.Query(factory, "usp_GetLocationAvailability", c =>
            {
                c.With("@City", SqlDbType.NVarChar, string.IsNullOrEmpty(city) ? null : city);
                c.With("@StartTime", SqlDbType.DateTime2, start);
                c.With("@EndTime", SqlDbType.DateTime2, end);
                c.With("@SlotType", SqlDbType.VarChar, string.IsNullOrEmpty(slotType) ? null : slotType);
            }, CommandType.StoredProcedure);
        }

        public DataTable GetAvailableSlots(int locationId, DateTime start, DateTime end, string slotType)
        {
            return DbHelper.Query(factory, "usp_GetAvailableSlots", c =>
            {
                c.With("@LocationId", SqlDbType.Int, locationId);
                c.With("@StartTime", SqlDbType.DateTime2, start);
                c.With("@EndTime", SqlDbType.DateTime2, end);
                c.With("@SlotType", SqlDbType.VarChar, string.IsNullOrEmpty(slotType) ? null : slotType);
            }, CommandType.StoredProcedure);
        }

        // ---------- Vehicles ----------
        public DataTable GetVehicles(int userId)
        {
            return DbHelper.Query(factory,
                "SELECT VehicleId, VehicleNumber, VehicleType FROM Vehicles WHERE UserId = @U ORDER BY VehicleNumber",
                c => c.With("@U", SqlDbType.Int, userId));
        }

        public DataRow GetVehicle(int userId, int vehicleId)
        {
            DataTable t = DbHelper.Query(factory,
                "SELECT VehicleId, VehicleNumber, VehicleType FROM Vehicles WHERE VehicleId = @V AND UserId = @U",
                c =>
                {
                    c.With("@V", SqlDbType.Int, vehicleId);
                    c.With("@U", SqlDbType.Int, userId);
                });
            return t.Rows.Count == 0 ? null : t.Rows[0];
        }

        /// <returns>false when the vehicle number is already registered.</returns>
        public bool AddVehicle(int userId, string vehicleNumber, string vehicleType)
        {
            try
            {
                DbHelper.NonQuery(factory,
                    "INSERT INTO Vehicles (UserId, VehicleNumber, VehicleType) VALUES (@U, @N, @T)", c =>
                    {
                        c.With("@U", SqlDbType.Int, userId);
                        c.With("@N", SqlDbType.VarChar, vehicleNumber);
                        c.With("@T", SqlDbType.VarChar, vehicleType);
                    });
                return true;
            }
            catch (SqlException ex) when (DbHelper.IsDuplicateKey(ex))
            {
                return false;
            }
        }
    }
}
