namespace ParkWise.DAL.Models
{
    public class UserInfo
    {
        public int UserId { get; set; }
        public int RoleId { get; set; }
        public string RoleName { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public string Phone { get; set; }
        public bool IsActive { get; set; }
    }

    public enum BookingOutcome
    {
        Success,
        SlotUnavailable,
        SlotInactive,
        VehicleInvalid,
        VehicleBusy
    }

    public class BookingResult
    {
        public BookingOutcome Outcome { get; set; }
        public int ReservationId { get; set; }
    }
}
