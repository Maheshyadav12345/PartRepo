using System;
using System.Data;
using System.Linq;
using System.Text.RegularExpressions;
using ParkWise.DAL;

namespace ParkWise.BLL
{
    public class ParkingService
    {
        public static readonly string[] SlotTypes = { "Car", "Bike", "EV" };
        private static readonly Regex SlotNumberRegex = new Regex(@"^[A-Za-z0-9\-]{1,20}$", RegexOptions.Compiled);
        private static readonly Regex PlateRegex = new Regex(@"^[A-Z0-9]{4,15}$", RegexOptions.Compiled);

        private readonly ParkingRepository repo = new ParkingRepository();

        // ---------- Locations ----------
        public DataTable GetCities() { return repo.GetCities(); }
        public DataTable GetAllLocations() { return repo.GetAllLocations(); }
        public DataRow GetLocation(int id) { return repo.GetLocation(id); }

        public ServiceResult SaveLocation(int id, string name, string address, string city, decimal rate, bool isActive)
        {
            name = (name ?? "").Trim(); address = (address ?? "").Trim(); city = (city ?? "").Trim();
            if (name.Length == 0 || name.Length > 100) return ServiceResult.Fail("Location name is required (max 100 characters).");
            if (address.Length == 0 || address.Length > 300) return ServiceResult.Fail("Address is required (max 300 characters).");
            if (city.Length == 0 || city.Length > 100) return ServiceResult.Fail("City is required (max 100 characters).");
            if (rate <= 0 || rate > 10000) return ServiceResult.Fail("Hourly rate must be between 0.01 and 10000.");

            repo.SaveLocation(id, name, address, city, Math.Round(rate, 2), isActive);
            return ServiceResult.Ok(id == 0 ? "Location added." : "Location updated.");
        }

        // ---------- Slots ----------
        public DataTable GetSlots(int locationId) { return repo.GetSlots(locationId); }
        public DataRow GetSlotInfo(int slotId) { return repo.GetSlotInfo(slotId); }

        public ServiceResult AddSlot(int locationId, string slotNumber, string slotType)
        {
            slotNumber = (slotNumber ?? "").Trim().ToUpperInvariant();
            if (!SlotNumberRegex.IsMatch(slotNumber)) return ServiceResult.Fail("Slot number may contain letters, digits and '-' (max 20).");
            if (!SlotTypes.Contains(slotType)) return ServiceResult.Fail("Choose a valid slot type.");
            return repo.AddSlot(locationId, slotNumber, slotType)
                ? ServiceResult.Ok("Slot added.")
                : ServiceResult.Fail("Slot " + slotNumber + " already exists at this location.");
        }

        public ServiceResult SetSlotActive(int slotId, bool isActive)
        {
            if (!isActive && repo.HasFutureReservations(slotId))
                return ServiceResult.Fail("This slot has upcoming or active reservations and cannot be deactivated yet.");
            repo.SetSlotActive(slotId, isActive);
            return ServiceResult.Ok(isActive ? "Slot activated." : "Slot deactivated.");
        }

        // ---------- Availability ----------
        public DataTable GetLocationAvailability(string city, DateTime start, DateTime end, string slotType)
        {
            return repo.GetLocationAvailability(city, start, end, slotType);
        }

        public DataTable GetAvailableSlots(int locationId, DateTime start, DateTime end, string slotType)
        {
            return repo.GetAvailableSlots(locationId, start, end, slotType);
        }

        // ---------- Vehicles ----------
        public DataTable GetVehicles(int userId) { return repo.GetVehicles(userId); }
        public DataRow GetVehicle(int userId, int vehicleId) { return repo.GetVehicle(userId, vehicleId); }

        public ServiceResult AddVehicle(int userId, string vehicleNumber, string vehicleType)
        {
            string plate = NormalizePlate(vehicleNumber);
            if (!PlateRegex.IsMatch(plate)) return ServiceResult.Fail("Enter a valid vehicle number (4-15 letters/digits).");
            if (!SlotTypes.Contains(vehicleType)) return ServiceResult.Fail("Choose a valid vehicle type.");
            return repo.AddVehicle(userId, plate, vehicleType)
                ? ServiceResult.Ok("Vehicle added.")
                : ServiceResult.Fail("This vehicle number is already registered.");
        }

        /// <summary>"ka 01-ab 1234" -> "KA01AB1234"</summary>
        public static string NormalizePlate(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return "";
            return new string(value.Where(char.IsLetterOrDigit).ToArray()).ToUpperInvariant();
        }
    }
}
