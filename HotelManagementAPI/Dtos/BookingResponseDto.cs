namespace HotelManagementAPI.Dtos
{
    public class BookingResponseDto
    {
        public int Id { get; set; }
        public int GuestId { get; set; }
        public int RoomId { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public int NumberOfGuests { get; set; }
        public decimal TotalPrice { get; set; }
        public string? Status { get; set; }
        public int NumberOfNights { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class OrderResponseDto
    {
        public List<BookingResponseDto> Bookings { get; set; } = new();
        public decimal TotalOrderPrice { get; set; }
    }
}
