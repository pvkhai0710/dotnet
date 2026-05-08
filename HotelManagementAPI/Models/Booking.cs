namespace HotelManagementAPI.Models
{
    public class Booking
    {
        public int Id { get; set; }
        public int GuestId { get; set; }
        public int RoomId { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public int NumberOfGuests { get; set; }
        public decimal TotalPrice { get; set; }
        public string? Status { get; set; } = "Pending"; // Pending, Confirmed, Cancelled, CheckedIn, CheckedOut
        public string? Notes { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public int NumberOfNights { get; set; }
        public DateTime? expectedCheckOutDate { get; set; }
        public string? Review { get; set; }
        public int? Rating { get; set; }
        
        // Foreign Keys
        public Guest? Guest { get; set; }
        public Room? Room { get; set; }
    }
}
