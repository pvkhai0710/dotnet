namespace HotelManagementAPI.Models
{
    public class Room
    {
        public int Id { get; set; }
        public int HotelId { get; set; }
        public int RoomTypeId { get; set; }
        public string? RoomNumber { get; set; }
        public decimal PricePerNight { get; set; }
        public bool IsAvailable { get; set; } = true;
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        // Foreign Keys
        public Hotel? Hotel { get; set; }
        public RoomType? RoomType { get; set; }
        
        // Navigation
        public ICollection<Booking>? Bookings { get; set; }
    }
}
