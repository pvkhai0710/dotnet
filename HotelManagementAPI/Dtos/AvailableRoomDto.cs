namespace HotelManagementAPI.Dtos
{
    public class AvailableRoomDto
    {
        public int Id { get; set; }
        public int HotelId { get; set; }
        public int RoomTypeId { get; set; }
        public string? RoomNumber { get; set; }
        public decimal PricePerNight { get; set; }
        public bool IsAvailable { get; set; }
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; }
        
        public IEnumerable<BookingInfoDto> Bookings { get; set; } = new List<BookingInfoDto>();
    }

    public class BookingInfoDto
    {
        public int RoomId { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public int NumberOfGuests { get; set; }
        public string? Status { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
