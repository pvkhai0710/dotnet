//tạo class DTO để nhận thông tin từ client bao gồm RoomId và StartDate, EndDate để kiểm tra xem phòng có sẵn hay không
namespace HotelManagementAPI.Dtos
{
    public class DateRangesDto
    {
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}