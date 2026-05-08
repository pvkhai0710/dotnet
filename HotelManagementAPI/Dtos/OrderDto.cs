namespace HotelManagementAPI.Dtos
{
    public class OrderDto
    {
        public int GuestId { get; set; }
        public int NumberOfGuests { get; set; }
        public required DateRangesDto DateRanges { get; set; }
        public List<OrderRoomDto> OrderRoomsDto { get; set; } = new();
    }
}