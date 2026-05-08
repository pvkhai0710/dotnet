namespace HotelManagementAPI.Dtos
{
    public class FilterRoomDto
    {
        public int? HotelId { get; set; }
        public int? RoomTypeId { get; set; }
        public DateRangeDto? Dates { get; set; }
        public PriceRangeDto? Prices { get; set; }
        public int? PageNumber { get; set; }
        public int? PageSize { get; set; }
    }

    public class DateRangeDto
    {
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }

    public class PriceRangeDto
    {
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
    }
}
