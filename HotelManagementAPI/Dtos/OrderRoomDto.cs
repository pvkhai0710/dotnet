namespace HotelManagementAPI.Dtos
{
    public class OrderRoomDto
    {
        public int Id { get; set; }
        public int HotelId { get; set; }
        public int RoomTypeId { get; set; }
        public string? RoomNumber { get; set; }
    }

}
